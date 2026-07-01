using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Airbnb.Data.Configurations
{
    public class LocationEntityTypeConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.ToTable("locations", "public");

            builder.HasKey(u => u.Id);

            builder.HasOne(l => l.Listing) 
                .WithOne(l => l.Location)
                .HasForeignKey<Location>(l => l.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(l => l.Longitude)
                .IsRequired();

            builder.Property(l => l.Latitude)
                .IsRequired();

            builder.Property(l => l.ListingId)
                .IsRequired();

            builder.Property(l => l.Country)
                .IsRequired();

            builder.Property(l => l.City)
                .IsRequired();

            builder.Property(l => l.Address)
                .IsRequired();
        }
    }
}
