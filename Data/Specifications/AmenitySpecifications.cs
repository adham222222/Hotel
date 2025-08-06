using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Specifications
{
	public class AmenitySpecifications : Specification<HotelAmenity>
	{
		public AmenitySpecifications(string? Name)
			: base(x =>
			x.Name == Name || string.IsNullOrEmpty(Name))
		{ }
	}
}
