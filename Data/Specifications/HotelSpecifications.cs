using Data.Entities;

namespace Data.Specifications
{
	public class HotelSpecifications : Specification<Hotel>
	{
		public HotelSpecifications(string? HotelName)
			: base(x=>x.HotelName == HotelName || string.IsNullOrEmpty(HotelName))
		{ }
	}
}
