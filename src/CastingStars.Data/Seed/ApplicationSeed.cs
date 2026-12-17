using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Seeds a pending application of the demo candidate for the first casting.</summary>
public class ApplicationSeed : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.HasData(new Application
        {
            Id = 1,
            CastingId = 1,
            CandidateId = SeedConstants.CandidateUserId,
            CoverLetter = "Здравейте! Имам опит в ученически театър и много бих искал да участвам.",
            Status = ApplicationStatuses.Pending,
            AppliedOn = SeedConstants.SeedDate.AddDays(1)
        });
    }
}
