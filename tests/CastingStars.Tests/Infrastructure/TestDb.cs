using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Domain;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Tests.Infrastructure;

/// <summary>Помощни методи за изолирана InMemory база за всеки тест.</summary>
public static class TestDb
{
    public static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    public static CastingStarsDbContext Create() =>
        new(new DbContextOptionsBuilder<CastingStarsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    public static async Task<User> AddUserAsync(CastingStarsDbContext db, string role, string? email = null)
    {
        var user = new User
        {
            FullName = $"{role} User",
            Email = email ?? $"{Guid.NewGuid():N}@test.local",
            PasswordHash = "x",
            Role = role
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public static async Task<Casting> AddCastingAsync(CastingStarsDbContext db, int organizerId, DateTime deadline, string title = "Casting")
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

    public static async Task<Application> AddApplicationAsync(CastingStarsDbContext db, int castingId, int candidateId, string status = ApplicationStatuses.Pending)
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
