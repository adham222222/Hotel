using Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTO
{
	public class AmenityDTO
	{
		[Required, MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		public HotelAmenity GetAmenity(AmenityDTO amenity)
		{
			return new HotelAmenity()
			{
				Name = amenity.Name,
			};
		}
	}
}
