using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
	public class Bill : BaseEntity
	{
		public required string Name { get; set; } = string.Empty;

		public required string Email { get; set; } = string.Empty;

		public DateOnly CheckInDate { get; set; } 

		public DateOnly CheckOutDate { get; set; }

		public required string HotelName { get; set; } = string.Empty;

		public required string Country { get; set; } = string.Empty;

		public required string City { get; set; } = string.Empty;

		public double Total { get; set; }

		public decimal discount { get; set; }


		public double PriceAfterDiscount { get; set; }

	}
}
