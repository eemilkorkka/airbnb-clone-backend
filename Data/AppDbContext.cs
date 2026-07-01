using Airbnb.Data.Configurations;
using Airbnb.Models;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<OptionalUserInfo> OptionalUserInfo { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new UserEntityTypeConfiguration().Configure(modelBuilder.Entity<User>());
            new OptionalUserInfoEntityTypeConfiguration().Configure(modelBuilder.Entity<OptionalUserInfo>());
            new ListingEntityTypeConfiguration().Configure(modelBuilder.Entity<Listing>());
            new LocationEntityTypeConfiguration().Configure(modelBuilder.Entity<Location>());
            new PhotoEntityTypeConfiguration().Configure(modelBuilder.Entity<Photo>());
            new ReservationEntityTypeConfiguration().Configure(modelBuilder.Entity<Reservation>());
            new WishlistEntityTypeConfiguration().Configure(modelBuilder.Entity<Wishlist>());
        }
    }
}
