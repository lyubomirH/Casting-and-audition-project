using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Assigns a role to each demo account.</summary>
public class UserRoleSeed : IEntityTypeConfiguration<IdentityUserRole<string>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
    {
        builder.HasData(
            new IdentityUserRole<string> { UserId = SeedConstants.AdminUserId, RoleId = SeedConstants.AdminRoleId },
            new IdentityUserRole<string> { UserId = SeedConstants.OrganizerUserId, RoleId = SeedConstants.OrganizerRoleId },
            new IdentityUserRole<string> { UserId = SeedConstants.CandidateUserId, RoleId = SeedConstants.CandidateRoleId });
    }
}
