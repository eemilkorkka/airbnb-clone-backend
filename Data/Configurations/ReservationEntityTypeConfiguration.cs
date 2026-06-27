using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Airbnb.Data.Configurations
{
    public class ReservationEntityTypeConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("reservations", "public");

            builder.HasKey(r => r.Id);

            builder.HasOne(r => r.Listing)
               .WithMany(l => l.Reservations)
               .HasForeignKey(r => r.ListingId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
