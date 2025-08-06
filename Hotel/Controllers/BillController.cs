using Data.Entities;
using Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class BillController(IUnitOfWork _unit) : Controller
	{
		[HttpPost("Issue a bill")]
		public IActionResult CreateBill(Reservation reservation)
		{


			Bill bill = reservation.GetBill(reservation,_unit);

			return Ok(bill);
		}
	}
}
