using Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTO
{
	public class PersonDTO
	{
		[Required,MaxLength(15)]
		public  string FirstName { get; set; } = string.Empty;

		[Required, MaxLength(15)]
		public string LastName { get; set; } = string.Empty;

		[Required, MaxLength(30)]
		public string Email { get; set; } = string.Empty;

		[Required, MaxLength(12), MinLength(8)]
		public string Password { get; set; } = string.Empty;

		[Required, MaxLength(100)]

		public string PhoneNumber { get; set; } = string.Empty;


		public Person GetPerson(PersonDTO personDTO)
		{
			return new Person
			{
				FirstName = personDTO.FirstName,
				LastName = personDTO.LastName,
				Email = personDTO.Email,
				PhoneNumber = personDTO.PhoneNumber,
			};
		}
	}
}
