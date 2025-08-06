using System.ComponentModel.DataAnnotations.Schema;
namespace Data.Entities
{
	public class HotelImages : BaseEntity 
	{
		[ForeignKey(nameof(Data.Entities.Hotel))]
		public required int HotelId { get; set; }


		public required string ImageURL { get; set; }


		public virtual Hotel? Hotel { get; set; } = null!;
	}
}
