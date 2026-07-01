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

            builder.HasOne(r => r.User)
               .WithMany(u => u.Reservations)
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.ListingId)
                .IsRequired();

            builder.Property(r => r.UserId)
                .IsRequired();

            builder.Property(r => r.CheckIn)
                .IsRequired();

            builder.Property(r => r.CheckOut)
                .IsRequired();

            builder.Property(r => r.Guests)
                .IsRequired();

            builder.Property(r => r.Adults)
               .IsRequired();

            builder.Property(r => r.Children)
               .IsRequired();

            builder.Property(r => r.Infants)
               .IsRequired();
        }
    }
}
