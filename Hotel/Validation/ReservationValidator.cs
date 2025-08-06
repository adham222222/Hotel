using Data.Interfaces;
using FluentValidation;
using Hotel.DTO;

namespace Hotel.Validation
{
	public  sealed class ReservationValidator :AbstractValidator<ReservationDTO>
	{
		private IRoomService _room;

		private ICityService _city;

		private ICountryService _country;

		
		public ReservationValidator(IRoomService room,ICountryService country,ICityService city)
		{
			_room = room;
			_country = country;
			_city = city;

			RuleFor(x => x.GuestID)
				.NotNull()
				.WithMessage("Guest ID Shouldn't be null");

			RuleFor(x => x.NumberOfNights)
				.Must(PositiveInteger)
				.WithMessage("Number of nights shouldn't be negative");

			RuleFor(x => x.City)
				.Must(CityExists)
				.WithMessage("City name is not valid");

			RuleFor(x => x.Country)
				.Must(CountryExists)
				.WithMessage("Country name is not valid");
			
		}
		private bool PositiveInteger(int numb)
		{
			return numb > 0;
		}

		private bool CityExists(string City)
		{
			var result  = _city.GetCityIdByName(City);
			return result > 0 && result is not null;
		}

		private bool CountryExists(string Country)
		{
			var result = _country.GetCountryIdByName(Country);

			return result > 0 && result is not null;	
		}

	}
}
