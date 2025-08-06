using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
	public class RoomImages : BaseEntity
	{
		[ForeignKey(nameof(Data.Entities.Room))]
		public required int RoomId { get; set; }

		public required string ImageURL { get; set; } = string.Empty;

		public virtual Room? Room { get; set; } = null!;
	}
}
