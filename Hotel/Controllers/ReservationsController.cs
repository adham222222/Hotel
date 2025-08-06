using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hotel.DTO;
using Hotel.Validation;
using Data.Interfaces;
using Reservation = Data.Entities.Reservation;
using Microsoft.AspNetCore.SignalR;
using Infrastructure.Data;

namespace Hotel.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ReservationsController : ControllerBase
	{
		private readonly IUnitOfWork _unit;
		private readonly ReservationValidator _validator;
		private readonly IHubContext<NotificationHub> _hubContext;

		public ReservationsController(IUnitOfWork unit, ReservationValidator validator,IHubContext<NotificationHub> ctx)
		{
			_unit = unit;
			_validator = validator;
			_hubContext = ctx;
		}

		[Authorize]
		[HttpPost("add")]
		public IActionResult MakeReservation(ReservationDTO reservation)
		{
			var result = _validator.Validate(reservation);
			if (!result.IsValid)
				return BadRequest(result.Errors);

			if (ReservationDTO.AnyReservationAtTheSameTime(reservation))
				return BadRequest("There are other reservations at the same time");

			_unit.genericRepository<Reservation>().Add(reservation.GetReservation(reservation, User));

			return Ok("Reservation Was Created Successfully");
		}

		[Authorize(Roles = "Admin,Manager")]
		[HttpPost("approve")]
		public async Task<IActionResult> ApproveReservation(int ReservationId)
		{
			var Reservation = _unit.genericRepository<Reservation>().GetByID(ReservationId);
			Reservation.ApproveReservation();

			await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Reservation Approved: " + ReservationId);
			return await GetResultOfOperation("Reservation Approving");
		}

		[Authorize]
		[HttpPost("cancel")]
		public async Task<IActionResult> CancelReservation(int ReservationId)
		{
			var Reservation = _unit.genericRepository<Reservation>().GetByID(ReservationId);
			Reservation.CancelReservation();
			await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Reservation Cancelled: " + ReservationId);
			return await GetResultOfOperation("Reservation Deletion");
		}

		[Authorize]
		[HttpPost("extend")]
		public async Task<IActionResult> ExtendReservation(int ReservationId, int NumOfDays)
		{
			var Reservation = _unit.genericRepository<Reservation>().GetByID(ReservationId);

			if (ReservationDTO.AnyReservationAtTheSameTime(ReservationDTO.GetDTO(Reservation), NumOfDays))
				return BadRequest("There are other reservations at the same time");

			Reservation.ExtendDaysOfReservation(_unit, ReservationId, NumOfDays);
			return await GetResultOfOperation("Reservation Extending");
		}

		[Authorize]
		[HttpPost("short")]
		public async Task<IActionResult> ShortenReservationDuration(int ReservationId, int NumOfDays)
		{
			var Reservation = _unit.genericRepository<Reservation>().GetByID(ReservationId);
			return await GetResultOfOperation("Shorten Reservation");
		}

		[Authorize(Roles = "Admin,Manager")]
		[HttpGet("list")]
		public IReadOnlyList<ReservationDTO> ListReservations()
		{
			return ReservationDTO.GetReservations().ToList();
		}

		[Authorize]
		[HttpGet("myBookings")]
		public IReadOnlyList<ReservationDTO> GetMyReservations(string guestId)
		{
			var Reservations = Reservation.GetReservationsWithInclue(guestId, _unit);
			return Reservations.Select(x => ReservationDTO.GetDTO(x)).ToList();
		}

		protected async Task<IActionResult> GetResultOfOperation(string action)
		{
			var result = await _unit.CompleteAsync();
			return result
				? Ok(action + " Was Done Successfully")
				: BadRequest("Something went wrong");
		}
	}
}