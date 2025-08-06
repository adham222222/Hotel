using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Hotel.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PeopleController(IPersonRepository _repo,IUnitOfWork _unit) : ControllerBase
	{
		[Authorize(Roles = "Admin,Manager")]
		[HttpGet("list")]
		public IReadOnlyList<PersonDTO> ListAll(string? Name)
		{
			PersonSpecifications personSpec = new PersonSpecifications(Name);

			var allPeople = _repo.GetAllPersons(personSpec);

			IReadOnlyList<PersonDTO> ListPeople =
				                            allPeople
				                           .Select(x=>new PersonDTO 
										   { Email =x.Email,FirstName = x.FirstName,LastName = x.LastName 
										   , PhoneNumber = x.PhoneNumber??"Phone Number was not provided"})
							               .ToList();
			       return ListPeople;
		}

		[Authorize(Roles = "Admin,Manager")]
		[HttpPut("get-by-email")]
		public ActionResult GetByEmail(string Email)
		{
			var item = _repo.GetByEmail(Email);

			if (item == null)
				return BadRequest("Email supported was not found");
			    

			    PersonDTO personDTO = new PersonDTO
				{
					FirstName = item.FirstName,
					LastName = item.LastName,
					Email = item.Email,
					PhoneNumber = item.PhoneNumber ?? "Phone Number was not provided"
				};
			  return Ok(personDTO);
		}

		[Authorize(Roles = "Admin,Manager")]
		[HttpDelete("delete-by-id")]

		public IActionResult DeletePerson(int id)
		{
			_repo.DeletePerson(id);

			    return GetActionResult("Person Deletion");
		}


		[Authorize(Roles = "Admin,Manager")]
		[HttpDelete("delete-by-Name")]
		public IActionResult DeleteByName(string name)
		{
			PersonSpecifications spec = new PersonSpecifications(name);
			var item = _repo.RemovePersonWithSpecification(spec);

			if (item == null)
				return NotFound($"No such guest with name of {name}");

			    return GetActionResult("Person Deletion By Name");
		}

		[Authorize]
		[HttpPost("apply-your-hotel")]
		public IActionResult ApplyYourApplication(HotelApplications application)
		{
			_unit.genericRepository<HotelApplications>().Add(application);

			return Ok("Your application was send successfully , we will call you back as soon as possible");
		}


		protected IActionResult GetActionResult(string action)
		{
			var result = _repo.SaveChanges() ;

			if (result.IsCompleted)
				return Ok(action + " Was Done Successfully");

			    return BadRequest("Something went wrong");
		}

	}
}
