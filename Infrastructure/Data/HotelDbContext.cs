using Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
	public class HotelDbContext : IdentityDbContext<Person> 
	{
		// Primary constructor for dependency injection
		public HotelDbContext(DbContextOptions<HotelDbContext> options)
			: base(options)
		{
		}

		// Add this constructor for design-time migrations (optional but recommended)
		public HotelDbContext()
		{
		}

		public DbSet<Person> People { get; set; }

		public DbSet<Hotel> Hotels { get; set; }

		public DbSet<Room> Rooms { get; set; }

		public DbSet<HotelAmenity> Amenities { get; set; }

		public DbSet<Country> Countries { get; set; }

		public DbSet<City> Cities { get; set; }

		public DbSet<Reservation> Reservations { get; set; }

		public DbSet<RoomImages> RoomImages { get; set; }

		public DbSet<HotelApplications> HotelApplications { get; set; }

		public DbSet<HotelImages> HotelImages { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				optionsBuilder.UseSqlServer("Server=.;Database=NewHotel;Trusted_Connection=True;TrustServerCertificate=True;");
			}
		}
	}
}