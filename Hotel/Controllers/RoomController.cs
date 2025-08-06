using Data.Entities;
using Data.Interfaces;
using Data.Specifications;
using Hotel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RoomController(IUnitOfWork _unit) : Controller
	{
		[HttpGet("List Rooms")]
		public IReadOnlyList<Room> ListRooms(double Price)
		{
			ISpecification<Room> spec = new Specification<Room>(x=>x.PricePerNight <= Price);

			var listAll = _unit.genericRepository<Room>().GetAll(spec);
			return listAll;
		}

		[HttpGet("Get Room By Hotel & room Number")]
		public IActionResult GetRoom(double? Price,int? HotelID,string? RoomNumber)
		{
			RoomSpecifications spec = new RoomSpecifications(Price,HotelID,RoomNumber);
			
			var item  =  _unit.genericRepository<Room>().GetItemWithSpecification(spec);

			if (item == null) return NotFound("Room with such specifications are not found");

			return Ok(item);
		}

		[HttpPost("Add Room")]
		public IActionResult AddRoom(RoomDTO roomDTO)
		{
			Room room = roomDTO.GetRoom(roomDTO);

			_unit.genericRepository<Room>().Add(room);

			return GetActionResult("Room Adding");
		}

		[HttpPut("Update Room")]
		public Room Update(Room room)
		{
			_unit.genericRepository<Room>().Update(room);
			if(_unit.CompleteAsync().Result)
			   return room;

			   throw new ArgumentException(nameof(room));
		}

		[HttpDelete("Delete Room")]
		public IActionResult Delete(int HotelID, string RoomID)
		{
			RoomSpecifications spec = new RoomSpecifications(null,HotelID,RoomID);
			var result = _unit.genericRepository<Room>().RemoveItemWithSpecification(spec);

			return GetActionResult("Room Deletion");
		}


		protected IActionResult GetActionResult(string action)
		{
			var result = _unit.CompleteAsync().Result;

			if (result)
				return Ok(action + " Was Done Successfully");

			return BadRequest("Something went wrong");
		}
	}
}
