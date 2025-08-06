using Data.Interfaces;
using Data.Specifications;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;



namespace Data.Entities
{
	public class Reservation : BaseEntity
	{
		public enum enReservationStatus { Pending, CheckOut, Cancelled, Approved };

		[ForeignKey(nameof(Data.Entities.Person))]
		public required string GuestID { get; set; }

		[ForeignKey(nameof(Data.Entities.Hotel))]
		public required int HotelID { get; set; }

		[ForeignKey(nameof(Data.Entities.Room))]
		public required int RoomID { get; set; }

		[ForeignKey(nameof(Data.Entities.Country))]
		public required int CountryID { get; set; }

		[ForeignKey(nameof(Data.Entities.City))]
		public required int CityID { get; set; }

		public required DateOnly CheckInDate { get; set; }
		public required DateOnly CheckOutDate { get; set; }

		public enReservationStatus Status { get; set; } = enReservationStatus.Pending;
		public int NumberOfNights { get; set; }


		public virtual Hotel Hotel { get; set; } = null!;
		public virtual Person Guest { get; set; } = null!;

		[DeleteBehavior(DeleteBehavior.NoAction)]
		public virtual Country Country { get; set; } = null!;
		public virtual City City { get; set; } = null!;
		public virtual Room Room { get; set; } = null!;

		public Bill GetBill(Reservation reservation, IUnitOfWork _unit)
		{

			ISpecification<Room, string> spec = new Specification<Room, string>(x => x.Id == reservation.RoomID);

			spec.Select = x => x.RoomNumber;
			var RoomNumber = _unit.genericRepository<Room>().GetItemWithSelect(spec);

			spec.Select = x => x.PricePerNight.ToString();

			var Price = _unit.genericRepository<Room>().GetItemWithSelect(spec);

			reservation.Status = enReservationStatus.CheckOut;

			_unit.genericRepository<Reservation>().Update(reservation);

			_unit.CompleteAsync();

			if (Price == null)
				throw new NullReferenceException(nameof(Price));

			int RealPrice = int.Parse(Price);
			return new Bill()
			{
				CheckInDate = reservation.CheckInDate,
				CheckOutDate = reservation.CheckOutDate,
				City = reservation.City.Name,
				Country = reservation.Country.Name,
				discount = 0,
				Email = reservation.Guest.Email ?? "No  Email was Provided",
				HotelName = reservation.Hotel.HotelName,
				Total = reservation.RoomID,
				PriceAfterDiscount = RealPrice * reservation.NumberOfNights,
				Name = reservation.Guest.FirstName + " " + reservation.Guest.LastName,
			};
		}

		public void ChangeReservationStatus(Reservation reservation, enReservationStatus NewStatus)
		{
			reservation.Status = NewStatus;
		}


		public void DecreaseReservationDuration(Reservation reservation, int NumOfDays)
		{
			reservation.CheckOutDate.AddDays(-NumOfDays);

			reservation.NumberOfNights = CheckOutDate.DayNumber - CheckInDate.DayNumber;
		}

		public void ApproveReservation()
		{
			if (this.Status != enReservationStatus.Pending)
				throw new InvalidOperationException("Can't approve non pending reservations");

			this.Status = enReservationStatus.Approved;
		}

		public void CancelReservation()
		{
			if (this.Status != enReservationStatus.Pending)
				throw new InvalidOperationException("Can't Cancel non pending  reservations");

			this.Status = enReservationStatus.Cancelled;
		}

		public static void ExtendDaysOfReservation(IUnitOfWork _unit, int ReservationId, int numOfDays)
		{
			var item = _unit.genericRepository<Reservation>().GetByID(ReservationId);
			item.CheckOutDate = item.CheckOutDate.AddDays(numOfDays);
			item.NumberOfNights += numOfDays;
		}

		public static IReadOnlyList<Reservation> GetReservationsWithInclue(string guestId, IUnitOfWork _unit)
		{
			ISpecification<Reservation> spec = new Specification<Reservation>(x => x.GuestID == guestId);
			spec.Include = new List<System.Linq.Expressions.Expression<Func<Reservation, object>>>();
			spec.Include.Add(x => x.Country);
			spec.Include.Add(x => x.City);
			spec.Include.Add(x => x.Hotel);
			spec.Include.Add(x => x.Room);


			var Reservations = _unit.genericRepository<Reservation>().GetAll(spec);


			return Reservations;
		}
		
		public static Reservation? GetReservationWithInclude(IUnitOfWork _unit)
		{
			ISpecification<Reservation> spec = new Specification<Reservation>(null);
			spec.Include = new List<System.Linq.Expressions.Expression<Func<Reservation, object>>>();
			spec.Include.Add(x => x.City);
			spec.Include.Add(x => x.Country);
			spec.Include.Add(x => x.Hotel);
			spec.Include.Add(x => x.Room);

			return _unit.genericRepository<Reservation>().GetItemWithSpecification(spec);
		}
	}
}
