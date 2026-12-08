using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Domain;
using CastingStars.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Data.Seed;

/// <summary>Начални (демонстрационни) данни за трите роли.</summary>
public static class DbSeeder
{
    /// <summary>Парола на всички демонстрационни акаунти.</summary>
    public const string DemoPassword = "Demo123!";

    private const string LegacySeedHash = "SEED_HASH";

    public static async Task SeedAsync(CastingStarsDbContext context, IPasswordHasher hasher)
    {
        await FixLegacyPasswordsAsync(context, hasher);

        if (await context.Users.AnyAsync()) return;

        var passwordHash = hasher.Hash(DemoPassword);

        var admin = new User
        {
            FullName = "Admin CastingStars",
            Email = "admin@castingstars.local",
            PasswordHash = passwordHash,
            Role = UserRoles.Admin,
            Bio = "Системен администратор",
            Popularity = 100
        };
        var organizer = new User
        {
            FullName = "Demo Organizer",
            Email = "organizer@castingstars.local",
            PasswordHash = passwordHash,
            Role = UserRoles.Organizer,
            Bio = "Организатор на кастинги",
            Popularity = 50
        };
        var candidate = new User
        {
            FullName = "Demo Candidate",
            Email = "candidate@castingstars.local",
            PasswordHash = passwordHash,
            Role = UserRoles.Candidate,
            Bio = "Начинаещ актьор",
            Popularity = 10
        };

        context.Users.AddRange(admin, organizer, candidate);
        await context.SaveChangesAsync();

        await SeedContentAsync(context, organizer, candidate);
    }

    /// <summary>
    /// Акаунтите от Етап 1 бяха създадени с фиктивен хеш.
    /// Заменяме го с реален хеш на демо паролата, за да може да се влиза с тях.
    /// </summary>
    private static async Task FixLegacyPasswordsAsync(CastingStarsDbContext context, IPasswordHasher hasher)
    {
        var legacyUsers = await context.Users.Where(u => u.PasswordHash == LegacySeedHash).ToListAsync();
        if (legacyUsers.Count == 0) return;

        foreach (var user in legacyUsers)
        {
            user.PasswordHash = hasher.Hash(DemoPassword);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedContentAsync(CastingStarsDbContext context, User organizer, User candidate)
    {
        var now = DateTime.UtcNow;

        var castings = new[]
        {
            new Casting
            {
                Title = "Главна роля в късометражен филм „Сянка“",
                Description = "Търсим актьор/актриса за главна роля в независим късометражен филм.",
                Requirements = "Възраст 20–30 г., актьорски опит, свободно време през март.",
                Location = "София",
                Deadline = now.AddDays(30),
                OrganizerId = organizer.Id
            },
            new Casting
            {
                Title = "Танцьори за музикален клип",
                Description = "Музикален клип на български изпълнител – нужни са 6 танцьори.",
                Requirements = "Хип-хоп или съвременен танц, предишен сценичен опит.",
                Location = "Пловдив",
                Deadline = now.AddDays(14),
                OrganizerId = organizer.Id
            },
            new Casting
            {
                Title = "Озвучаване на рекламен спот",
                Description = "Търсим глас за 30-секунден радио спот.",
                Requirements = "Добра дикция, домашно студио е предимство.",
                Location = "Онлайн",
                Deadline = now.AddDays(-2),
                OrganizerId = organizer.Id
            }
        };
        context.Castings.AddRange(castings);

        context.Projects.Add(new Project
        {
            Title = "Монолог от „Хамлет“",
            Description = "Видеозапис на монолога „Да бъдеш или не“ от ученическа постановка.",
            MediaUrl = "https://www.youtube.com/",
            OwnerId = candidate.Id
        });

        await context.SaveChangesAsync();

        context.Applications.Add(new Application
        {
            CastingId = castings[0].Id,
            CandidateId = candidate.Id,
            CoverLetter = "Здравейте! Имам опит в ученически театър и много бих искал да участвам.",
            Status = ApplicationStatuses.Pending
        });

        await context.SaveChangesAsync();
    }
}
