using CastingStars.Domain.Security;
using CastingStars.Services.Accounts;
using CastingStars.Services.Admin;
using CastingStars.Services.Applications;
using CastingStars.Services.Auditions;
using CastingStars.Services.Castings;
using CastingStars.Services.Popularity;
using CastingStars.Services.Projects;
using CastingStars.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace CastingStars.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Регистрира услугите от бизнес слоя в DI контейнера.</summary>
    public static IServiceCollection AddCastingStarsServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        services.AddScoped<IPopularityService, PopularityService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ICastingService, CastingService>();
        services.AddScoped<IApplicationService, ApplicationService>();
        services.AddScoped<IAuditionService, AuditionService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
