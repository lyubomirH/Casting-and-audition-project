using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Domain.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.CoverLetter).HasMaxLength(2000);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(20);

        // Един кандидат може да кандидатства само веднъж по даден кастинг.
        builder.HasIndex(a => new { a.CastingId, a.CandidateId }).IsUnique();

        builder.HasOne(a => a.Casting)
            .WithMany(c => c.Applications)
            .HasForeignKey(a => a.CastingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, за да се избегнат множество каскадни пътища (User -> Casting -> Application).
        builder.HasOne(a => a.Candidate)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.CandidateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
