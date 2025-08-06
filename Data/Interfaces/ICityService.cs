namespace Data.Interfaces
{
	public interface ICityService
	{
		int? GetCityIdByName(string cityName);

		bool? IsCityInCountry(int countryId, int cityId);

		int? GetCountryIdByCity(int countryId);
	}
}
