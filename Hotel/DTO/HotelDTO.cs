using Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTO
{
	public class HotelDTO
	{
		[Required,MaxLength(150)]
		public  string HotelName { get; set; } = string.Empty;

		[Required, Range(0.1, 5)]
		public double Stars { get; set; }

		[Required, MaxLength(50)]
		public string Country { get; set; } = string.Empty;

		[Required, MaxLength(50)]
		public string City { get; set; } = string.Empty;

		[Required, MaxLength(150)]
		public string ImageURL { get; set; } = string.Empty;


		public List<HotelAmenity>? Amenities { get; set; }


		public Data.Entities.Hotel GetHotel(HotelDTO hotelDTO)
		{
			return new Data.Entities.Hotel
			{
				HotelName = hotelDTO.HotelName,
				City = hotelDTO.City,
				ImageURL = hotelDTO.ImageURL,
				Stars = hotelDTO.Stars,
				Country = hotelDTO.Country,
			};
		}
	}
}
