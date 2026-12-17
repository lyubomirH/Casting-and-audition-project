using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Seeds one demo account per role. All of them use <see cref="SeedConstants.DemoPassword"/>.</summary>
public class UserSeed : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasData(
            CreateUser(SeedConstants.AdminUserId, SeedConstants.AdminEmail, "Admin CastingStars",
                "Системен администратор", popularity: 100),
            CreateUser(SeedConstants.OrganizerUserId, SeedConstants.OrganizerEmail, "Demo Organizer",
                "Организатор на кастинги", popularity: 33),
            CreateUser(SeedConstants.CandidateUserId, SeedConstants.CandidateEmail, "Demo Candidate",
                "Начинаещ актьор", popularity: 15));
    }

    private static ApplicationUser CreateUser(string id, string email, string fullName, string bio, int popularity) => new()
    {
        Id = id,
        UserName = email,
        NormalizedUserName = email.ToUpperInvariant(),
        Email = email,
        NormalizedEmail = email.ToUpperInvariant(),
        EmailConfirmed = true,
        PasswordHash = SeedConstants.DemoPasswordHash,
        // Fixed stamps keep the seed data stable between migrations.
        SecurityStamp = id.Replace("-", string.Empty).ToUpperInvariant(),
        ConcurrencyStamp = id,
        LockoutEnabled = true,
        FullName = fullName,
        Bio = bio,
        Popularity = popularity,
        CreatedOn = SeedConstants.SeedDate
    };
}
