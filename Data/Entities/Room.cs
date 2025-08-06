using Data.Interfaces;
using Data.Specifications;
using System.ComponentModel.DataAnnotations;

namespace Data.Entities
{
	public class Room : BaseEntity
	{
		public required int HotelID { get; set; }

		[MaxLength(100),MinLength(1)]
		public required string RoomNumber { get; set; }

		[Range(0.1,double.MaxValue)]
		public required double PricePerNight { get; set; }

		public string? Description { get; set; }
		public Hotel? hotel { get; set; }

		bool IsAvailable { get; set; }


		protected int GetRoomSpecifications(string RoomNumber, IUnitOfWork _unit)
		{
			ISpecification<Room, int> RoomSpec = new Specification<Room, int>
				(x => x.RoomNumber ==RoomNumber);

			RoomSpec.Select = x => x.Id;

			var RoomId = _unit.genericRepository<Room>().GetItemWithSelect(RoomSpec);

			return RoomId;
		}

	}
}
