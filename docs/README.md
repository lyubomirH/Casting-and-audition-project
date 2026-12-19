# CastingStars – платформа за кастинги и прослушвания

Дипломен проект: многослойно уеб приложение (ASP.NET Core MVC, .NET 10, EF Core, MS SQL Server),
което съчетава социална мрежа за таланти със система за управление на кастинги и прослушвания.

- **GitHub хранилище:** https://github.com/lyubomirH/Casting-and-audition-project
- **Документация:** [docs/documentation.docx](https://github.com/lyubomirH/Casting-and-audition-project/blob/main/docs/documentation.docx)
- **Отчет за Етап 2:** [docs/stage-2-report.md](stage-2-report.md)

## Структура на решението

| Проект | Предназначение |
|---|---|
| `src/CastingStars.Data` | Слой за данни: entity класове (`ApplicationUser`, Project, Casting, Application, Audition), константи за роли/статуси, `CastingStarsDbContext` (наследява `IdentityDbContext`), папка `Configurations` (`IEntityTypeConfiguration<T>` за всяка таблица), папка `Seed` (начални данни чрез `HasData`) и папка `Migrations` |
| `src/CastingStars.Services` | Бизнес логика – услуги за кастинги, кандидатури, прослушвания, проекти, потребители, Popularity, администрация |
| `src/CastingStars.Web` | ASP.NET Core MVC – контролери, view модели, Razor изгледи; ASP.NET Core Identity с готовите страници за вход, регистрация и управление на акаунта (`/Identity/Account/...`) |
| `tests/CastingStars.Tests` | xUnit Unit тестове на бизнес логиката (EF Core InMemory) |
| `.github/workflows/ci.yml` | GitHub Actions – restore, build, test + покритие |

## Стартиране

Изисквания: .NET SDK 10, MS SQL Server (локално или в Docker).

1. Задайте низа за връзка с базата чрез **User Secrets** (не се пази в хранилището):

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=CastingStars;User Id=sa;Password=<вашата-парола>;TrustServerCertificate=true;" --project src/CastingStars.Web
   ```

2. Стартирайте приложението (в режим Development миграциите се прилагат автоматично; началните данни са част от миграцията):

   ```powershell
   dotnet run --project src/CastingStars.Web --launch-profile https
   ```

**Бърза демонстрация без SQL Server** – данните се пазят в паметта до спиране на приложението:

```powershell
$env:Database__UseInMemory = "true"; dotnet run --project src/CastingStars.Web --launch-profile https
```

### Демонстрационни акаунти

Парола за всички: `Demo123!`. Новорегистрираните потребители получават ролята Кандидат; администраторът може да ги направи Организатори от „Админ панел → Потребители“.

| Роля | Имейл |
|---|---|
| Кандидат | candidate@castingstars.local |
| Организатор | organizer@castingstars.local |
| Администратор | admin@castingstars.local |

## Миграции

Миграциите се генерират само с инструментите на EF Core (не се пишат ръчно):

```powershell
dotnet ef migrations add <Име> --project src/CastingStars.Data --startup-project src/CastingStars.Web
dotnet ef database update --project src/CastingStars.Data --startup-project src/CastingStars.Web
```

> База, създадена с миграциите отпреди въвеждането на Identity, трябва да се изтрие (`dotnet ef database drop`) и да се създаде наново.

## Тестове

```powershell
dotnet test CastingStars.slnx --collect:"XPlat Code Coverage"
```

42 Unit теста (бизнес логика и начални данни); покритие на бизнес слоя (`CastingStars.Services`) ≈ 96%.
