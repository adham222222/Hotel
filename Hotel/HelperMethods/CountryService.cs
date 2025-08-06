using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Infrastructure.Data;

namespace Hotel.HelperMethods
{
	public class CountryService(HotelDbContext ctx) : ICountryService
	{
		public int? GetCountryIdByName(string countryName)
		{
			ISpecification<Country> spec = new Specification<Country>(null);
			int? id = ctx.Countries.Where(x => x.Name == countryName).Select(x=>x.Id).FirstOrDefault();
			if (id == null)
				throw new ArgumentNullException(nameof(id));
			return id;
		}
	}
}
