using CastingStars.Domain.Security;
using CastingStars.Services.Accounts;
using CastingStars.Services.Castings;
using Microsoft.Extensions.DependencyInjection;

namespace CastingStars.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Регистрира услугите от бизнес слоя в DI контейнера.</summary>
    public static IServiceCollection AddCastingStarsServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ICastingService, CastingService>();

        return services;
    }
}
