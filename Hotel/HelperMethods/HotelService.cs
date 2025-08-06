using Data.Interfaces;
using Infrastructure.Data;

namespace Hotel.HelperMethods
{
	public class HotelService(HotelDbContext _ctx) : IHotelService
	{
		public int? GetHotelIdByName(string name)
		{
		    int id = _ctx.Hotels.Where(x=>x.HotelName.ToLower() == name.ToLower()).Select(x=>x.Id).FirstOrDefault();

			return id;
		}
	}
}
