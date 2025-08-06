using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Hotel.HelperMethods;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace Hotel.Controllers
{
	[Authorize(Roles = "Admin")]
	[ApiController]
	[Route("api/[controller]")]
	public class AdminController(IUnitOfWork _unit,IHubContext<NotificationHub> _hub,UserManager<Person> _manager,IPersonRepository _person) : Controller
	{

		[HttpGet("list-hotel-applications")]
		public IActionResult ListHotelApplications()
		{
			var item = _unit.genericRepository<HotelApplications>().GetAll(new Specification<HotelApplications>(null));


			return Ok(item);
		}

		[HttpPut("apporve-application/{id}")]

		public async Task<IActionResult> ApproveApplication(int id,string userEmail)
		{
			var item = _unit.genericRepository<HotelApplications>().GetByID(id);

			if (item == null)
				return BadRequest("No such Application was found");

			item.Status = "Approved";



			var user = _manager.FindByEmailAsync(userEmail);

			if (user == null)
			{
				return Unauthorized("Error Occured");
			}

			Person Person = _person.GetByEmail(userEmail) ;

			await _manager.AddToRoleAsync(Person,"Manager");

			Data.Entities.Hotel hotel = new Data.Entities.Hotel
			{
				City = item.City,
				Country = item.Country,
				Stars = 1.1,
				HotelName = item.HotelName,
				ImageURL =  "Default.jpg"
			};

			_unit.genericRepository<Data.Entities.Hotel>().Add(hotel);

			EmailService.SendEmail("adhamnajy@gmail.com",userEmail,"Your Hotel Was Approved Successfully");

			return Ok();
		}

		[HttpPut("decline-application/{id}")]

		public IActionResult DeclineApplication(int id,string userEmail)
		{
			var item = _unit.genericRepository<HotelApplications>().GetByID(id);

			if (item == null)
				return BadRequest("No such Application was found");


			if (item.Status.ToLower() != "pending")
				return BadRequest("Can't approved non pending applications");

			item.Status = "Declined";

			EmailService.SendEmail("adhamnajy@gmail.com",userEmail,"Your Hotel Application Was Declined unfortunately");

			return Ok("Email ");
		}


	}
}
