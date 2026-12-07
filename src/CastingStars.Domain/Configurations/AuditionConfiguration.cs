using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Domain.Configurations;

public class AuditionConfiguration : IEntityTypeConfiguration<Audition>
{
    public void Configure(EntityTypeBuilder<Audition> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Location).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Notes).HasMaxLength(1000);
        builder.Property(a => a.Feedback).HasMaxLength(2000);

        builder.ToTable(t => t.HasCheckConstraint("CK_Audition_Score", "[Score] IS NULL OR ([Score] >= 1 AND [Score] <= 10)"));

        builder.HasOne(a => a.Application)
            .WithOne(app => app.Audition)
            .HasForeignKey<Audition>(a => a.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
