using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Airbnb.Data.Configurations
{
    public class WishlistEntityTypeConfiguration : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            builder.ToTable("wishlists", "public");

            builder.HasKey(w => w.Id);

            builder.HasOne(w => w.User)
                .WithMany(u => u.Wishlists)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(w => w.Listings)
                .WithMany(l => l.Wishlists)
                .UsingEntity(j => j.ToTable("wishlist_listings"));

            builder.Property(w => w.UserId)
                .IsRequired();

            builder.Property(w => w.Title)
                .IsRequired();
        }
    }
}
