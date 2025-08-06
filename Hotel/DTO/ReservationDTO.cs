using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Infrastructure.Data;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using Reservation = Data.Entities.Reservation;
namespace Hotel.DTO
{
	public  class ReservationDTO
	{
		public int ReservationID { get; set; } 
		public string GuestID { get; set; } = string.Empty;

		[Required]
		public string HotelName { get; set; } = string.Empty;

		[Required]
		public string RoomNumber { get; set; } = string.Empty;

		[Required]

		public string Country { get; set; } = string.Empty;

		[Required]

		public string City { get; set; } = string.Empty;

		[Required]

		public int NumberOfNights { get; set; }

		[Required]

		public DateOnly CheckInDate {  get; set; }


		public Reservation GetReservation( ReservationDTO reservation,ClaimsPrincipal User)
		{
			IUnitOfWork _unit = GetIUnitOfWork();

			var city = _unit.genericRepository<City>().GetItemWithSpecification(new Specification<City>(x => x.Name == reservation.City));
			var country = _unit.genericRepository<Country>().GetItemWithSpecification(new Specification<Country>(x=>x.Name == reservation.Country));
			var Hotel = _unit.genericRepository<Data.Entities.Hotel>().GetItemWithSpecification(new Specification<Data.Entities.Hotel>(x=>x.HotelName == reservation.HotelName ));
			var Room = _unit.genericRepository<Room>().GetItemWithSpecification(new Specification<Room>(x=>x.RoomNumber == reservation.RoomNumber));


			if (city == null )
				throw new Exception(nameof(City));

			if (country == null )
				throw new Exception(nameof(Country));

			if (Hotel == null)
				throw new Exception(nameof(Hotel));

			if (Room == null)
				throw new Exception(nameof(Room));

			return new Reservation()
			{
				CheckInDate = reservation.CheckInDate,
				CheckOutDate = reservation.CheckInDate.AddDays(reservation.NumberOfNights),
				CityID = city.Id,
				HotelID = Hotel.Id,
				CountryID = country.Id,
				RoomID = Room.Id,
				GuestID = reservation.GuestID,
				NumberOfNights = reservation.NumberOfNights,
				Status = Reservation.enReservationStatus.Pending
			};
		}

		public static ReservationDTO GetDTO(Reservation reservation)
		{

			var reservationAfterInclude = Reservation.GetReservationWithInclude(GetIUnitOfWork());

			if (reservationAfterInclude == null)
				throw new ArgumentNullException(nameof(Reservation));

			return new ReservationDTO
			{
				ReservationID = reservation.Id,
				HotelName = reservationAfterInclude.Hotel.HotelName,
				RoomNumber = reservationAfterInclude.Room.RoomNumber,
				Country = reservationAfterInclude.Country.Name,
				City = reservationAfterInclude.City.Name,
				CheckInDate = reservation.CheckInDate,
				GuestID = reservation.GuestID,
				NumberOfNights = reservation.NumberOfNights
			};
		}

		public static bool AnyReservationAtTheSameTime(ReservationDTO reservationDTO,int? NumOfDays = null)
		{
			var Reservations = GetReservations();


			var OtherReservations = Reservations
											 .Where(x => x.RoomNumber == reservationDTO.RoomNumber
												&& (x.ReservationID != reservationDTO.ReservationID));

			if (OtherReservations.Any())
			{
				foreach (var item in OtherReservations)
				{
					var checkInDate = reservationDTO.CheckInDate;
					var checkoutdateAfterExtend = reservationDTO.CheckInDate.AddDays(reservationDTO.NumberOfNights + NumOfDays?? 0);
					if (checkInDate <= item.CheckInDate.AddDays(item.NumberOfNights)
						&& checkoutdateAfterExtend >= item.CheckInDate)
						return true;
				}
			}

			return false;
		}

		public static List<ReservationDTO> GetReservations(Reservation.enReservationStatus? reservationStatus = null)
		{
			ISpecification<Reservation> spec = new Specification<Reservation>(null);
			var list = GetIUnitOfWork().genericRepository<Reservation>()
							.GetAll(spec)
							.Where(a => a.Status == reservationStatus
											   || reservationStatus == null);
			return list.Select(x=>GetDTO(x))
					   .ToList();
		}

		private static IUnitOfWork GetIUnitOfWork()
		{
			return new UnitOfWork(new HotelDbContext());
		}

	}
}
