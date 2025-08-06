using Data.Interfaces;
using Data.Specifications;
using System.ComponentModel.DataAnnotations;

namespace Data.Entities
{
	public class Country : BaseEntity
	{
		[MaxLength(100)]
		public required string Name { get; set; }

		protected int GetCountrySpecifications(string CountryName, IUnitOfWork _unit)
		{


			ISpecification<Country, int> spec = new Specification<Country, int>
				                                (x => x.Name.ToLower()
			                                    == CountryName.ToLower());
			spec.Select = x => x.Id;

			var CountryId = _unit.genericRepository<Country>().GetItemWithSelect(spec);

			return CountryId;
		}

	}
}
