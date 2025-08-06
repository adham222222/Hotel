using Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTO
{
	public class RoomDTO
	{
		[Required]
		public  int HotelID { get; set; }

		[Required,MaxLength(100), MinLength(1)]
		public  string RoomNumber { get; set; } = string.Empty;

		[Required,Range(0.1, double.MaxValue)]
		public  double PricePerNight { get; set; }


		public Room GetRoom(RoomDTO roomDTO)
		{
			return new Room
			{
				HotelID = roomDTO.HotelID,
				PricePerNight = roomDTO.PricePerNight,
				RoomNumber = roomDTO.RoomNumber,
			}; ;
		}
	}
}
