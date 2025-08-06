using Data.Interfaces;
using Data.Specifications;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
	public  class City : BaseEntity
	{
		[MaxLength(100)]
		public required string Name { get; set; }

		[MaxLength(220)]
		public required int CountryID { get; set; }

		[ForeignKey("CountryID")]
		public Country? country { get; set; }

		protected int GetCitySpecifications(string CityName, IUnitOfWork _unit)
		{
			ISpecification<City, int> CitySpec = new Specification<City, int>(x => x.Name.ToLower() == CityName.ToLower());

			CitySpec.Select = x => x.Id;

			var CityId = _unit.genericRepository<City>().GetItemWithSelect(CitySpec);
			return CityId;
		}
	}
}
