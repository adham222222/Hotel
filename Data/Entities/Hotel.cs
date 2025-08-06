using Data.Interfaces;
using Data.Specifications;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
	public class Hotel : BaseEntity
	{
		[MaxLength(150)]
		public required string HotelName { get; set; }

		[Range(0.1,5)]
		public double Stars { get; set; }

		[MaxLength(50)]
		public  required string Country { get; set; }

		[MaxLength(50)]
		public required string City { get; set; }

		[MaxLength(150)]
		public required string ImageURL { get; set; }

	    [NotMapped]
		public List<string>? HotelAmenityNames { get; set; } = new List<string>();


		protected int GetHotelSpecifications(string HotelName, IUnitOfWork _unit)
		{
			ISpecification<Hotel, int> HotelSpec = new Specification<Hotel, int>
													  (x => x.HotelName.ToLower() == HotelName.ToLower());

			HotelSpec.Select = x => x.Id;

			var HotelId = _unit.genericRepository<Hotel>().GetItemWithSelect(HotelSpec);

			return HotelId;
		}
	}
}
