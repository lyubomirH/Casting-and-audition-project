using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Domain.Configurations;

public class CastingConfiguration : IEntityTypeConfiguration<Casting>
{
    public void Configure(EntityTypeBuilder<Casting> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Description).IsRequired().HasMaxLength(4000);
        builder.Property(c => c.Requirements).HasMaxLength(2000);
        builder.Property(c => c.Location).HasMaxLength(150);
        builder.HasIndex(c => c.Deadline);

        builder.HasOne(c => c.Organizer)
            .WithMany(u => u.OrganizedCastings)
            .HasForeignKey(c => c.OrganizerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
