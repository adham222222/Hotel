using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Data.Entities
{
	public class Person :  IdentityUser
	{
		[MaxLength(15)]
		public string FirstName { get; set; } = string.Empty;

		[MaxLength(15)]
		public string LastName { get; set; } = string.Empty;

		protected string GetGuestSpecifications( ClaimsPrincipal User)
		{
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
				throw new ArgumentNullException(nameof(userId));

			return userId;
		}

	}
}
