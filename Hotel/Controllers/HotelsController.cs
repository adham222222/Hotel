using Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Data.Entities;
using Hotel.DTO;
using Data.Specifications;
using Microsoft.AspNetCore.Authorization;
using Hotel.Validation;
namespace Hotel.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize(Roles = "Admin,Receptionist,Manager,Guest")]
	public class HotelsController(IUnitOfWork _unit,HotelValidator _validator) : Controller
	{

		[HttpGet("list")]
		public IReadOnlyList<Data.Entities.Hotel> ListAll(string? HotelName)
		{
			HotelSpecifications spec = new HotelSpecifications(HotelName);

			var listAll = _unit.genericRepository<Data.Entities.Hotel>().GetAll(spec);
			    return listAll;
		}

		[HttpGet("get-by-name")]
		[Authorize]
		public IActionResult GetByName(string HotelName)
		{
			ISpecification<Data.Entities.Hotel, string> spec = new Specification<Data.Entities.Hotel,string>(null);

			spec.Select = x => x.HotelName;

			var hotel = _unit.genericRepository<Data.Entities.Hotel>().GetItemWithSpecification(spec);

			   return Ok(hotel);
		}

		[HttpGet("get-by-id")]
		public Data.Entities.Hotel Get(int id)
		{
			return _unit.genericRepository<Data.Entities.Hotel>().GetByID(id);
		}

		[HttpDelete("delete")]
		[Authorize(Roles = "Admin,Manager")]
		public IActionResult Delete(int id)
		{
			_unit.genericRepository<Data.Entities.Hotel>().Delete(id);

			     return GetActionResult("Hotel Deletion");
		}

		[HttpPut("update")]
		[Authorize(Roles = "Admin,Manager")]
        public IActionResult Update(Data.Entities.Hotel hotel)
		{
			var result = _validator.Validate(hotel);

			if (!result.IsValid)
				return BadRequest(result.Errors);

			_unit.genericRepository<Data.Entities.Hotel>().Update(hotel);

			_unit.CompleteAsync();
			    return Ok(hotel);	
		}

		[HttpPost("add")]
		[Authorize(Roles = "Admin,Manager")]
		public IActionResult AddHotel(HotelDTO hotelDTO)
		{
			Data.Entities.Hotel hotel = hotelDTO.GetHotel(hotelDTO);

			var result = _validator.Validate(hotel);

			if (!result.IsValid)
				return BadRequest(result.Errors);

			_unit.genericRepository<Data.Entities.Hotel>().Add(hotel);

			    return GetActionResult("Hotel adding");
		}

		
		protected IActionResult GetActionResult(string action)
		{
			try
			{
				var result = _unit.CompleteAsync().Result;

				if (result)
					return Ok(action + " Was Done Successfully");
				return BadRequest("SomeThing Went wrong");
			}
			catch (Exception ex)
			{
				return StatusCode(500,ex.Message);
			}
		}

        protected Data.Entities.Hotel GetHotelWithSpecification(string HotelName)
		{
			ISpecification<Data.Entities.Hotel> spec = new Specification<Data.Entities.Hotel>(x => x.HotelName == HotelName);

			var Hotel = _unit.genericRepository<Data.Entities.Hotel>().GetItemWithSpecification(spec);

			if (Hotel == null)
				throw new ArgumentNullException(nameof(HotelName));

		
			    return Hotel;
		}

		protected HotelAmenity GetamenityByID(int AmenityId)
		{

			var Check = _unit.genericRepository<HotelAmenity>().GetByID(AmenityId);

			if (Check == null)
				throw new ArgumentNullException(nameof(HotelAmenity) + " the id was null");
			
			    return Check;
		}

	}
}
