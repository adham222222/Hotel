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
	[Authorize(Roles = "Admin,Manger,Receptionist")]
	public class AmenityController(IUnitOfWork _unit) : Controller
	{
		[HttpGet("List Amenities")]
		public IReadOnlyList<HotelAmenity> GetAll(string? Name)
		{
			ISpecification<HotelAmenity> spec = new Specification<HotelAmenity>(x=>x.Name == Name || Name == null);

			var ListAll = _unit.genericRepository<HotelAmenity>().GetAll(spec);
			return ListAll;
		}

		[HttpDelete("Delete Amenity")]
		public IActionResult Delete(int id)
		{
			_unit.genericRepository<HotelAmenity>().Delete(id);
			return NoContent();
		}

		[HttpPost("Add Amenity")]
		public IActionResult AddAmenity(AmenityDTO amenityDTO)
		{
			HotelAmenity amenity = new HotelAmenity
			{ 
				Name = amenityDTO.Name
			};
			_unit.genericRepository<HotelAmenity>().Add(amenity);
			_unit.CompleteAsync();
			return NoContent();
		}

		[HttpPut("Update Amenity")]
		public HotelAmenity UpdateAmenity(HotelAmenity amenity)
		{
			_unit.genericRepository<HotelAmenity>().Update(amenity);
			_unit.CompleteAsync();
			return amenity;
		}
	}
}
