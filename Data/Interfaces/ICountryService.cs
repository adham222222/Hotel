namespace Data.Interfaces
{
	public interface ICountryService
	{
		int? GetCountryIdByName(string countryName);
	}
}
