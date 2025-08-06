using Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Hotel.Services
{
	public class JwtService
	{
		private readonly IConfiguration _configuration;

		public JwtService(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public async Task<string> GenerateToken(Person user, SignInManager<Person> manager)
		{
			string secretKey = _configuration["Jwt:Key"];
			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Name, user.Email),
				new Claim(ClaimTypes.Email, user.Email)
			}; 

			var userRoles = await manager.UserManager.GetRolesAsync(user);
			foreach (var role in userRoles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role)); // Ensure this is added
			}


			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.UtcNow.AddMinutes(60),
				SigningCredentials = credentials,
				Issuer = _configuration["Jwt:Issuer"],
				Audience = _configuration["Jwt:Audience"],

			};

			var handler = new JsonWebTokenHandler();

			string token = handler.CreateToken(tokenDescriptor);

			return token;
		}
	}
}




//using Data.Entities;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//namespace Hotel.Services
//{
//	public class JwtService
//	{
//		private readonly IConfiguration _configuration;

//		public JwtService(IConfiguration configuration)
//		{
//			_configuration = configuration;
//		}

//		public async Task<string> GenerateToken(Person user, SignInManager<Person> manager)
//		{
//			string secretKey = _configuration["Jwt:Key"];
//			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
//			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//			// Get user roles first
//			var userRoles = await manager.UserManager.GetRolesAsync(user);

//			// Create claims list including roles
//			var claims = new List<Claim>
//			{
//				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//				new Claim(ClaimTypes.Name, user.Email),
//				new Claim(ClaimTypes.Email, user.Email)
//				//,
//				//new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
//				//new Claim(JwtRegisteredClaimNames.Email, user.Email),
//				//new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//			};

//			// Add all roles as separate Role claims
//			foreach (var role in userRoles)
//			{
//				claims.Add(new Claim(ClaimTypes.Role, role));
//			}

//			// FIXED: Use proper DateTime handling
//			var now = DateTime.UtcNow;
//			var expires = now.AddMinutes(60);

//			var tokenDescriptor = new SecurityTokenDescriptor
//			{
//				Subject = new ClaimsIdentity(claims),
//				Expires = expires,
//				NotBefore = now, // Add this for clarity
//				IssuedAt = now,  // Add this for clarity
//				SigningCredentials = credentials,
//				Issuer = _configuration["Jwt:Issuer"],
//				Audience = _configuration["Jwt:Audience"]
//			};

//			var handler = new JwtSecurityTokenHandler();
//			var token = handler.CreateToken(tokenDescriptor);
//			var tokenString = handler.WriteToken(token);

//			// Debug output
//			Console.WriteLine($"=== TOKEN GENERATION DEBUG ===");
//			Console.WriteLine($"User ID: {user.Id}");
//			Console.WriteLine($"User Email: {user.Email}");
//			Console.WriteLine($"Roles: {string.Join(", ", userRoles)}");
//			Console.WriteLine($"Issued At: {now:yyyy-MM-dd HH:mm:ss} UTC");
//			Console.WriteLine($"Expires At: {expires:yyyy-MM-dd HH:mm:ss} UTC");
//			Console.WriteLine($"Token Length: {tokenString.Length}");
//			Console.WriteLine($"Issuer: {_configuration["Jwt:Issuer"]}");
//			Console.WriteLine($"Audience: {_configuration["Jwt:Audience"]}");
//			Console.WriteLine("================================");

//			return tokenString;
//		}
//	}
//}