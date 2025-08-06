using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Infrastructure.Data;

namespace Hotel.HelperMethods
{
	public  class CityService(HotelDbContext city) : ICityService
	{
		public  int? GetCityIdByName(string cityName)
		{
			ISpecification<City> spec = new Specification<City>(null);
			int id = city.Cities.Where(x => x.Name == cityName).Select(x=>x.Id).FirstOrDefault();
			return id;
		}

		public  int? GetCountryIdByCity(int cityId)
		{
			ISpecification<City> spec = new Specification<City>(null);
			int countryId = city.Cities.Where(x => x.Id == cityId).Select(x => x.CountryID).FirstOrDefault();
			return countryId;
		}

		public  bool? IsCityInCountry(int countryId, int cityId)
		{
			return countryId == GetCountryIdByCity(cityId);
		}
	}
}
