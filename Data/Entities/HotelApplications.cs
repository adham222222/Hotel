using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
	public class HotelApplications : BaseEntity
	{
		public required string ApplicantEmail { get; set; }

		public required string HotelName { get; set; }

		public required string Country { get; set; } 

		public required string City { get; set; } 


		public required string Address { get; set; }


		public string Status { get; set; } = "Pending";

	}
}
