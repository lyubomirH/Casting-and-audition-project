# CastingStars – платформа за кастинги и прослушвания

Дипломен проект: многослойно уеб приложение (ASP.NET Core MVC, .NET 10, EF Core, MS SQL Server),
което съчетава социална мрежа за таланти със система за управление на кастинги и прослушвания.

- **GitHub хранилище:** https://github.com/lyubomirH/Casting-and-audition-project
- **Документация:** [docs/documentation.docx](https://github.com/lyubomirH/Casting-and-audition-project/blob/main/docs/documentation.docx)
- **Отчет за Етап 2:** [docs/stage-2-report.md](stage-2-report.md)

## Структура на решението

| Проект | Предназначение |
|---|---|
| `src/CastingStars.Data` | Entity класове (User, Project, Casting, Application, Audition) и константи за роли/статуси |
| `src/CastingStars.Domain` | `CastingStarsDbContext`, конфигурации, миграции, хеширане на пароли, начални данни |
| `src/CastingStars.Services` | Бизнес логика – услуги за акаунти, кастинги, кандидатури, прослушвания, проекти, потребители, Popularity, администрация |
| `src/CastingStars.Web` | ASP.NET Core MVC – контролери, view модели, Razor изгледи, автентикация |
| `tests/CastingStars.Tests` | xUnit Unit тестове на бизнес логиката (EF Core InMemory) |
| `.github/workflows/ci.yml` | GitHub Actions – restore, build, test + покритие |

## Стартиране

Изисквания: .NET SDK 10, MS SQL Server (локално или в Docker).

1. Задайте низа за връзка с базата чрез **User Secrets** (не се пази в хранилището):

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=CastingStars;User Id=sa;Password=<вашата-парола>;TrustServerCertificate=true;" --project src/CastingStars.Web
   ```

2. Стартирайте приложението (в режим Development миграциите и началните данни се прилагат автоматично):

   ```powershell
   dotnet run --project src/CastingStars.Web --launch-profile https
   ```

**Бърза демонстрация без SQL Server** – данните се пазят в паметта до спиране на приложението:

```powershell
$env:Database__UseInMemory = "true"; dotnet run --project src/CastingStars.Web --launch-profile https
```

### Демонстрационни акаунти

Парола за всички: `Demo123!`

| Роля | Имейл |
|---|---|
| Кандидат | candidate@castingstars.local |
| Организатор | organizer@castingstars.local |
| Администратор | admin@castingstars.local |

## Тестове

```powershell
dotnet test CastingStars.slnx --collect:"XPlat Code Coverage"
```

55 Unit теста; покритие на бизнес слоя (`CastingStars.Services`) ≈ 95%.
