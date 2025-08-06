using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Data.Interfaces;
using Microsoft.AspNetCore.Identity;
using Data.Entities;
using System.Security.Claims;
using Hotel.Extensions;
using Data.Specifications;
namespace Hotel.Controllers
{
	[Authorize(Roles = "Manager")]
	[ApiController]
	[Route("api/[controller]")]
	public class HotelOwnerController(IUnitOfWork _unit) : Controller
	{
		[HttpGet("get-my-hotels")]
		public IActionResult GetMyHotels()
		{
			var email = User.FindFirstValue(ClaimTypes.Email);

			var hotels = _unit.genericRepository<Data.Entities.Hotel>().GetAll(new Specification<Data.Entities.Hotel>(null));


			if (hotels == null)
				return Ok();


			    return Ok(hotels);
		}
	}
}
