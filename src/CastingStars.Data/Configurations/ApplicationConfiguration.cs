using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.CoverLetter).HasMaxLength(2000);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(20);

        // A candidate can apply to a given casting only once.
        builder.HasIndex(a => new { a.CastingId, a.CandidateId }).IsUnique();

        builder.HasOne(a => a.Casting)
            .WithMany(c => c.Applications)
            .HasForeignKey(a => a.CastingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict to avoid multiple cascade paths (ApplicationUser -> Casting -> Application).
        builder.HasOne(a => a.Candidate)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.CandidateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
