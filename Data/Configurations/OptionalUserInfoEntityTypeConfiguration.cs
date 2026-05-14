using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Airbnb.Data.Configurations
{
    public class OptionalUserInfoEntityTypeConfiguration : IEntityTypeConfiguration<OptionalUserInfo>
    {
        public void Configure(EntityTypeBuilder<OptionalUserInfo> builder)
        {
            builder.ToTable("optional_user_info", "public");
            
            builder.HasKey(o => o.Id);

            builder.Property(o => o.UserId)
                .IsRequired();

            builder.HasOne<User>()
                .WithOne(u => u.OptionalUserInfo)
                .HasForeignKey<OptionalUserInfo>(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(o => o.School)
                    .HasMaxLength(40);

            builder.Property(o => o.Work)
                    .HasMaxLength(20);

            builder.Property(o => o.Pets)
                    .HasMaxLength(40);

            builder.Property(o => o.MostUselessSkill)
                    .HasMaxLength(40);

            builder.Property(o => o.FunFact)
                    .HasMaxLength(40);

            builder.Property(o => o.SpendTooMuchTimeOn)
                    .HasMaxLength(40);

            builder.Property(o => o.FavoriteSongInHighSchool)
                    .HasMaxLength(40);

            builder.Property(o => o.BiographyTitle)
                    .HasMaxLength(40);

            builder.Property(o => o.ObsessedWith)
                     .HasMaxLength(40);

            builder.Property(o => o.MostUselessSkill)
                     .HasMaxLength(40);
        }
    }
}
