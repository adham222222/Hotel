using Data.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Authentication;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Extensions
{
	public static class ClaimsPrincipalExtensions
	{
		public static string GetEmail(this ClaimsPrincipal user)
		{
			var email = user.FindFirstValue(ClaimTypes.Email)
				 ?? throw new AuthenticationException("Email claim not found");
			return email;
		}
		public static async Task<Person> GetUserByEmailWithAddress(this UserManager<Person> userManager,
	   ClaimsPrincipal user)
		{
			var User = await userManager.Users
			.FirstOrDefaultAsync(x => x.Email == user.GetEmail()) ?? throw new AuthenticationException("User was not found");
			return User;
		}
	}
}
