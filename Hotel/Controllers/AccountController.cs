using Data.Entities;
using Hotel.DTO;
using Hotel.Extensions;
using Hotel.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Hotel.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AccountController(SignInManager<Person> manager, JwtService _jwtService) : Controller
	{
		[HttpPost("Register")]
		public async Task<IActionResult> RegisterAsync(PersonDTO person)
		{

			Person user = new Person
			{
				FirstName = person.FirstName,
				LastName = person.LastName,
				Email = person.Email,
				UserName = person.Email,
				PhoneNumber = person.PhoneNumber
			};

			var result = await manager.UserManager.CreateAsync(user, person.Password);

			if (!result.Succeeded)
			{
				foreach (var error in result.Errors)
				{
					ModelState.AddModelError(error.Code, error.Description);
				}

				return ValidationProblem();
			}


			var res = await manager.UserManager.AddToRoleAsync(user, "Guest");

			if (res.Succeeded)
			{
				Console.WriteLine("Role was added successfully");
			}
			else
			{
				foreach(var error in res.Errors)
				{
					Console.WriteLine(error);
				}
			}
			return NoContent();
		}

		[Authorize]
		[HttpPost("Logout")]
		public async Task<IActionResult> Logout()
		{
			await manager.SignOutAsync();
			return Ok();
		}

		[HttpGet("user-info")]
		public async Task<ActionResult> GetUserInfo()
		{
			if (User.Identity?.IsAuthenticated == false) return NoContent();

			var user = await manager.UserManager.GetUserByEmailWithAddress(User);

			return Ok(new
			{
				user.FirstName,
				user.LastName,
				user.Email
			});
		}


		[HttpPost("Login")]
		public async Task<IActionResult> Login(PersonDTO model)
		{
			if (!ModelState.IsValid)
			{
				return ValidationProblem(ModelState);
			}

			var user = await manager.UserManager.FindByEmailAsync(model.Email);
			if (user == null)
			{
				Console.WriteLine($"Login failed: User not found for email {model.Email}");
				return Unauthorized(new { Message = "Invalid login attempt" });
			}
			


			var passwordValid = await manager.UserManager.CheckPasswordAsync(user, model.Password);

		

			if (passwordValid)
			{
				var token = _jwtService.GenerateToken(user, manager);

				return Ok(new
				{
					Token = token
				});
			}

			return Unauthorized(new { Message = "Invalid login attempt" });
		}
		[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
		[HttpGet("debug-auth")]
		public IActionResult DebugAuth()
		{
			var authHeader = Request.Headers.Authorization.ToString();

			return Ok(new
			{
				AuthorizationHeader = authHeader,
				HasAuthHeader = !string.IsNullOrEmpty(authHeader),
				HeaderStartsWithBearer = authHeader.StartsWith("Bearer "),

				IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
				AuthenticationType = User.Identity?.AuthenticationType,
				Name = User.Identity?.Name,
				NameIdentifier = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
				Email = User.FindFirst(ClaimTypes.Email)?.Value,

				Claims = User.Claims.Select(c => new
				{
					Type = c.Type,
					Value = c.Value
				}).ToList(),
				ClaimsCount = User.Claims.Count(),

				RequestPath = Request.Path,
				RequestMethod = Request.Method
			});
		}


		[HttpGet("test-jwt-key")]
		public IActionResult TestJwtKey()
		{
			var token = Request.Headers.Authorization.ToString().Replace("Bearer ", "");

			try
			{
				var handler = new JwtSecurityTokenHandler();
				var jsonToken = handler.ReadJwtToken(token);

				return Ok(new
				{
					TokenParsed = true,
					Claims = jsonToken.Claims.Select(c => new { c.Type, c.Value }),
					Issuer = jsonToken.Issuer,
					Audience = jsonToken.Audiences,
					Expires = jsonToken.ValidTo,
					SecretKeyUsedInGeneration = "Check your token generation code"
				});
			}
			catch (Exception ex)
			{
				return Ok(new { Error = ex.Message });
			}
		}

	}
}


