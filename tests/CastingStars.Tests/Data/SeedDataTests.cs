using CastingStars.Data;
using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Data.Seed;
using CastingStars.Services.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Tests.Data;

/// <summary>Проверки на началните данни от папка Seed (HasData).</summary>
public class SeedDataTests
{
    private static async Task<CastingStarsDbContext> CreateSeededAsync()
    {
        var db = new CastingStarsDbContext(new DbContextOptionsBuilder<CastingStarsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        // EnsureCreated прилага HasData, както и миграцията InitialCreate.
        await db.Database.EnsureCreatedAsync();
        return db;
    }

    [Fact]
    public async Task Seed_ContainsAllRoles_AndOneDemoUserPerRole()
    {
        using var db = await CreateSeededAsync();

        Assert.Equal(UserRoles.All.OrderBy(r => r), await db.Roles.Select(r => r.Name!).OrderBy(r => r).ToListAsync());
        Assert.Equal(UserRoles.Admin, await db.GetRoleAsync(SeedConstants.AdminUserId));
        Assert.Equal(UserRoles.Organizer, await db.GetRoleAsync(SeedConstants.OrganizerUserId));
        Assert.Equal(UserRoles.Candidate, await db.GetRoleAsync(SeedConstants.CandidateUserId));
    }

    [Fact]
    public async Task Seed_DemoPasswordHash_IsValidIdentityHash()
    {
        using var db = await CreateSeededAsync();
        var hasher = new PasswordHasher<ApplicationUser>();

        foreach (var user in await db.Users.ToListAsync())
        {
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash!, SeedConstants.DemoPassword);
            Assert.Equal(PasswordVerificationResult.Success, result);
            Assert.Equal(user.Email!.ToUpperInvariant(), user.NormalizedEmail);
        }
    }

    [Fact]
    public async Task Seed_ContainsSampleCastingsProjectAndApplication()
    {
        using var db = await CreateSeededAsync();

        Assert.Equal(3, await db.Castings.CountAsync(c => c.OrganizerId == SeedConstants.OrganizerUserId));
        Assert.Equal(1, await db.Projects.CountAsync(p => p.OwnerId == SeedConstants.CandidateUserId));
        var application = await db.Applications.SingleAsync();
        Assert.Equal(SeedConstants.CandidateUserId, application.CandidateId);
        Assert.Equal(ApplicationStatuses.Pending, application.Status);
    }
}
