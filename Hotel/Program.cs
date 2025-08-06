using Data.Entities;
using Data.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Hotel.Services;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Hotel.HelperMethods;
using FluentValidation;
using Hotel.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSignalR();
builder.Services.AddDbContext<HotelDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<ReservationValidator>();
builder.Services.AddScoped(typeof(IGeneric<>), typeof(GenericRepository<>));
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<HotelValidator>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<NotificationHub>();	
builder.Services.AddEndpointsApiExplorer();

// SIMPLE SWAGGER WITH JWT
builder.Services.AddSwaggerGen(c =>
{
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter your JWT token"
	});
	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			new string[] {}
		}
	});
});

// CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyMethod()
			  .AllowAnyHeader()
			  ;
	});
});

// CONFIGURE IDENTITY FIRST
builder.Services.AddIdentity<Person, IdentityRole>(options =>
{
	// Optional: Configure identity options
	options.Password.RequireDigit = true;
	options.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<HotelDbContext>()
.AddDefaultTokenProviders();


//builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

try
{
	builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
	Console.WriteLine("UnitOfWork registered successfully");
}
catch (Exception ex)
{
	Console.WriteLine($"Error registering UnitOfWork: {ex.Message}");
	Console.WriteLine($"Stack trace: {ex.StackTrace}");
}


builder.Services.AddAuthentication(options =>
{

	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
	options.SaveToken = true;
	options.RequireHttpsMetadata = false;
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ClockSkew = TimeSpan.Zero,
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		ValidAudience = builder.Configuration["Jwt:Audience"],
		IssuerSigningKey = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
		// Additional validation parameters
		RequireExpirationTime = true,
		ValidateActor = false,
		ValidateTokenReplay = false
	};

	// COMPLETE DEBUGGING EVENTS
	options.Events = new JwtBearerEvents
	{
		OnMessageReceived = context =>
		{

			return Task.CompletedTask;
		},
		OnAuthenticationFailed = context =>
		{

			return Task.CompletedTask;
		},
		OnTokenValidated = context =>
		{

			foreach (var claim in context.Principal?.Claims ?? new List<Claim>())
			{
				Console.WriteLine($"  {claim.Type}: {claim.Value}");
			}
			return Task.CompletedTask;
		},
		OnChallenge = context =>
		{

			return Task.CompletedTask;
		},
		OnForbidden = context =>
		{

			return Task.CompletedTask;
		}
	};
});

// Add Authorization services with default policy
builder.Services.AddAuthorization(options =>
{
	// Set default policy to require authentication
	options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
		.RequireAuthenticatedUser()
		.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
		.Build();
});

var app = builder.Build();


if (app.Environment.IsDevelopment()) 
{
	app.UseSwagger();
	app.UseSwaggerUI(c=>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel V1");
	});
}
else
{
	// In production, you might want to use a different approach for serving Swagger
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel V1");
		c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
	});
}


app.UseCors("AllowAll");

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run();


