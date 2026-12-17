using CastingStars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CastingStars.Data.Seed;

/// <summary>Seeds sample castings of the demo organizer (two open, one expired).</summary>
public class CastingSeed : IEntityTypeConfiguration<Casting>
{
    public void Configure(EntityTypeBuilder<Casting> builder)
    {
        builder.HasData(
            new Casting
            {
                Id = 1,
                Title = "Главна роля в късометражен филм „Сянка“",
                Description = "Търсим актьор/актриса за главна роля в независим късометражен филм.",
                Requirements = "Възраст 20–30 г., актьорски опит, свободно време през март.",
                Location = "София",
                Deadline = new DateTime(2027, 3, 31, 21, 0, 0, DateTimeKind.Utc),
                OrganizerId = SeedConstants.OrganizerUserId,
                CreatedOn = SeedConstants.SeedDate
            },
            new Casting
            {
                Id = 2,
                Title = "Танцьори за музикален клип",
                Description = "Музикален клип на български изпълнител – нужни са 6 танцьори.",
                Requirements = "Хип-хоп или съвременен танц, предишен сценичен опит.",
                Location = "Пловдив",
                Deadline = new DateTime(2027, 2, 28, 21, 0, 0, DateTimeKind.Utc),
                OrganizerId = SeedConstants.OrganizerUserId,
                CreatedOn = SeedConstants.SeedDate
            },
            new Casting
            {
                Id = 3,
                Title = "Озвучаване на рекламен спот",
                Description = "Търсим глас за 30-секунден радио спот.",
                Requirements = "Добра дикция, домашно студио е предимство.",
                Location = "Онлайн",
                Deadline = new DateTime(2026, 11, 30, 21, 0, 0, DateTimeKind.Utc),
                OrganizerId = SeedConstants.OrganizerUserId,
                CreatedOn = SeedConstants.SeedDate
            });
    }
}
