using Data.Interfaces;
using FluentValidation;

namespace Hotel.Validation
{
	public class HotelValidator:AbstractValidator<Data.Entities.Hotel>
	{
		IHotelService _hotel;
		ICityService _city;
		ICountryService _country;
		public HotelValidator(IHotelService hotel, ICityService city, ICountryService country)
		{
			_hotel = hotel;
			_city = city;
			_country = country;
			RuleFor(x => x.HotelName)
				.Must(HotelExists)
				.WithMessage("No hotel with such name");

			RuleFor(x => x.City)
				.Must(CityExists)
				.WithMessage("No city with such name") ;

			RuleFor(x => x.Country)
				.Must(CountryExists)
				.WithMessage("No country with such name");
		}

		private bool HotelExists(string HotelName)
		{
			var result = _hotel.GetHotelIdByName(HotelName);

			return result > 0 && result is not null;
		}

		private bool CityExists(string CityName)
		{
			var result = _city.GetCityIdByName(CityName);

			return result >0 && result is not null;
		}

		private bool CountryExists(string CityName)
		{
			var result = _country.GetCountryIdByName(CityName);

			return result > 0 && result is not null;
		}
	}
}
