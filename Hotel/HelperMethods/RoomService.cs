using Data.Interfaces;
using Infrastructure.Data;

namespace Hotel.HelperMethods
{
	public class RoomService(HotelDbContext _ctx) : IRoomService
	{
		public int? GetRoomIdByNumber(string id)
		{
			int ID = _ctx.Rooms.Where(x=>x.RoomNumber.ToLower() == id.ToLower()).Select(x=>x.Id).FirstOrDefault();
			return ID;
		}
	}
}
