using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Bio).HasMaxLength(1000);
        builder.Property(u => u.ProfilePictureUrl).HasMaxLength(500);

        // Popularity: default 0, range 0..100
        builder.Property(u => u.Popularity).HasDefaultValue(0);
        builder.ToTable(t => t.HasCheckConstraint("CK_User_Popularity", "[Popularity] >= 0 AND [Popularity] <= 100"));
    }
}
