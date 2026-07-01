using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Airbnb.Data.Configurations
{
    public class PhotoEntityTypeConfiguration : IEntityTypeConfiguration<Photo>
    {
        public void Configure(EntityTypeBuilder<Photo> builder)
        {
            builder.ToTable("photos", "public");

            builder.HasKey(u => u.Id);

            builder.HasOne(p => p.Listing)       
               .WithMany(l => l.Photos)          
               .HasForeignKey(p => p.ListingId) 
               .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.Url)
                .IsRequired();

            builder.Property(p => p.ListingId)
                .IsRequired();

            builder.Property(p => p.IsCover)
                .IsRequired();
        }
    }
}
