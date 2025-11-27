using Microsoft.EntityFrameworkCore;

namespace AirBB.Models
{
    public class AirBBContext : DbContext
    {
        public AirBBContext(DbContextOptions<AirBBContext> options)
            : base(options)
        {
        }

        // -------------------- DbSets --------------------
        public DbSet<Location> Locations { get; set; } = null!;
        public DbSet<Residence> Residences { get; set; } = null!;
        public DbSet<Reservation> Reservations { get; set; } = null!;
        public DbSet<AppUser> AppUsers { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;


        // -------------------- Seeding --------------------
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------- LOCATIONS -----------
            modelBuilder.Entity<Location>().HasData(
                new Location { LocationId = 1, Name = "Chicago", Region = "Illinois" },
                new Location { LocationId = 2, Name = "New York", Region = "New York" },
                new Location { LocationId = 3, Name = "Miami", Region = "Florida" },
                new Location { LocationId = 4, Name = "Atlanta", Region = "Georgia" }
            );


            // ----------- RESIDENCES -----------
            modelBuilder.Entity<Residence>().HasData(

                // ---- Chicago ----
                new Residence
                {
                    ResidenceId = 1,
                    Name = "Chicago Loop Apartment",
                    ResidencePicture = "chi1.jpg",
                    LocationId = 1,
                    OwnerId = 1,
                    Accommodation = "Full Apartment",
                    Bedrooms = 2,
                    Bathrooms = 2m,
                    BuiltYear = 2000,
                    GuestNumber = 4,
                    PricePerNight = 180m
                },
                new Residence
                {
                    ResidenceId = 2,
                    Name = "River North Condo",
                    ResidencePicture = "chi2.jpg",
                    LocationId = 1,
                    OwnerId = 1,
                    Accommodation = "Condo Suite",
                    Bedrooms = 1,
                    Bathrooms = 1m,
                    BuiltYear = 2005,
                    GuestNumber = 2,
                    PricePerNight = 140m
                },

                // ---- New York ----
                new Residence
                {
                    ResidenceId = 3,
                    Name = "Midtown Loft",
                    ResidencePicture = "ny1.jpg",
                    LocationId = 2,
                    OwnerId = 2,
                    Accommodation = "Loft",
                    Bedrooms = 1,
                    Bathrooms = 1m,
                    BuiltYear = 2010,
                    GuestNumber = 3,
                    PricePerNight = 220m
                },
                new Residence
                {
                    ResidenceId = 4,
                    Name = "Brooklyn Brownstone",
                    ResidencePicture = "ny2.jpg",
                    LocationId = 2,
                    OwnerId = 2,
                    Accommodation = "Brownstone Home",
                    Bedrooms = 2,
                    Bathrooms = 1m,
                    BuiltYear = 1995,
                    GuestNumber = 4,
                    PricePerNight = 200m
                },

                // ---- Miami ----
                new Residence
                {
                    ResidenceId = 5,
                    Name = "Miami Beach House",
                    ResidencePicture = "miami1.jpg",
                    LocationId = 3,
                    OwnerId = 3,
                    Accommodation = "Beach House",
                    Bedrooms = 3,
                    Bathrooms = 2m,
                    BuiltYear = 2012,
                    GuestNumber = 6,
                    PricePerNight = 260m
                },
                new Residence
                {
                    ResidenceId = 6,
                    Name = "South Beach Condo",
                    ResidencePicture = "miami2.jpg",
                    LocationId = 3,
                    OwnerId = 3,
                    Accommodation = "Condo",
                    Bedrooms = 1,
                    Bathrooms = 1m,
                    BuiltYear = 2015,
                    GuestNumber = 2,
                    PricePerNight = 180m
                },

                // ---- Atlanta ----
                new Residence
                {
                    ResidenceId = 7,
                    Name = "Suburban Family Home",
                    ResidencePicture = "atlanta1.jpg",
                    LocationId = 4,
                    OwnerId = 4,
                    Accommodation = "Family House",
                    Bedrooms = 3,
                    Bathrooms = 2m,
                    BuiltYear = 2003,
                    GuestNumber = 5,
                    PricePerNight = 190m
                },
                new Residence
                {
                    ResidenceId = 8,
                    Name = "Downtown Apartment",
                    ResidencePicture = "atlanta2.jpg",
                    LocationId = 4,
                    OwnerId = 4,
                    Accommodation = "Apartment",
                    Bedrooms = 2,
                    Bathrooms = 1m,
                    BuiltYear = 2008,
                    GuestNumber = 3,
                    PricePerNight = 160m
                }
            );
        }
    }
}
