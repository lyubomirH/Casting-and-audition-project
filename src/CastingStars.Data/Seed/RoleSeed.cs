using CastingStars.Data.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Seeds the three application roles.</summary>
public class RoleSeed : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            CreateRole(SeedConstants.CandidateRoleId, UserRoles.Candidate),
            CreateRole(SeedConstants.OrganizerRoleId, UserRoles.Organizer),
            CreateRole(SeedConstants.AdminRoleId, UserRoles.Admin));
    }

    private static IdentityRole CreateRole(string id, string name) => new()
    {
        Id = id,
        Name = name,
        NormalizedName = name.ToUpperInvariant(),
        ConcurrencyStamp = id
    };
}
