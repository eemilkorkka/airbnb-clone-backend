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
        }
    }
}
