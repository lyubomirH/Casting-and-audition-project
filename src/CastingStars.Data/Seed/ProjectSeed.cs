using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Seeds a sample project of the demo candidate.</summary>
public class ProjectSeed : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasData(new Project
        {
            Id = 1,
            Title = "Монолог от „Хамлет“",
            Description = "Видеозапис на монолога „Да бъдеш или не“ от ученическа постановка.",
            MediaUrl = "https://www.youtube.com/",
            OwnerId = SeedConstants.CandidateUserId,
            CreatedOn = SeedConstants.SeedDate
        });
    }
}
