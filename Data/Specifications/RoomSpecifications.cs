using Data.Entities;

namespace Data.Specifications
{
	public class RoomSpecifications : Specification<Room>
	{
		public RoomSpecifications(double? PricePerNight, int? HotelID, string? RoomID) :
			base(x =>
			(x.PricePerNight == PricePerNight || PricePerNight == null ? true : false)
			&&
			(x.HotelID == HotelID || HotelID == null ? true : false)
			&&
			(x.RoomNumber == RoomID || string.IsNullOrEmpty(RoomID)))
		{

		}
	}
}
