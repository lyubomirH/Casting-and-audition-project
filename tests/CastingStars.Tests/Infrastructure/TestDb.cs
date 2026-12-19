using CastingStars.Data;
using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Tests.Infrastructure;

/// <summary>Помощни методи за изолирана InMemory база за всеки тест.</summary>
public static class TestDb
{
    public static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>База само с трите роли (без останалите начални данни от папка Seed).</summary>
    public static CastingStarsDbContext Create()
    {
        var db = new CastingStarsDbContext(new DbContextOptionsBuilder<CastingStarsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        db.Roles.AddRange(UserRoles.All.Select(role => new IdentityRole(role) { NormalizedName = role.ToUpperInvariant() }));
        db.SaveChanges();
        return db;
    }

    /// <summary>Добавя потребител и му задава Identity роля.</summary>
    public static async Task<ApplicationUser> AddUserAsync(CastingStarsDbContext db, string role, string? email = null)
    {
        email ??= $"{Guid.NewGuid():N}@test.local";
        var user = new ApplicationUser
        {
            FullName = $"{role} User",
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant()
        };
        db.Users.Add(user);

        var identityRole = await db.Roles.SingleAsync(r => r.Name == role);
        db.UserRoles.Add(new IdentityUserRole<string> { UserId = user.Id, RoleId = identityRole.Id });
        await db.SaveChangesAsync();
        return user;
    }

    public static async Task<Casting> AddCastingAsync(CastingStarsDbContext db, string organizerId, DateTime deadline, string title = "Casting")
    {
        var casting = new Casting
        {
            Title = title,
            Description = "Описание на кастинга",
            Location = "София",
            Deadline = deadline,
            OrganizerId = organizerId
        };
        db.Castings.Add(casting);
        await db.SaveChangesAsync();
        return casting;
    }

    public static async Task<Application> AddApplicationAsync(CastingStarsDbContext db, int castingId, string candidateId, string status = ApplicationStatuses.Pending)
    {
        var application = new Application
        {
            CastingId = castingId,
            CandidateId = candidateId,
            CoverLetter = "Мотивационно писмо",
            Status = status
        };
        db.Applications.Add(application);
        await db.SaveChangesAsync();
        return application;
    }
}
