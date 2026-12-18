using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CastingStars.Web.Infrastructure;

/// <summary>
/// UserManager, който допълва регистрацията от готовите Identity страници:
/// всеки нов потребител получава ролята Кандидат и име по подразбиране.
/// Организатори се определят от администратора (Админ панел → Потребители).
/// </summary>
public class CastingStarsUserManager : UserManager<ApplicationUser>
{
    public CastingStarsUserManager(
        IUserStore<ApplicationUser> store,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IEnumerable<IUserValidator<ApplicationUser>> userValidators,
        IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<UserManager<ApplicationUser>> logger)
        : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
    }

    public override async Task<IdentityResult> CreateAsync(ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(user.FullName))
        {
            var source = user.Email ?? user.UserName ?? string.Empty;
            user.FullName = source.Split('@')[0];
        }

        var result = await base.CreateAsync(user);
        if (!result.Succeeded) return result;

        var roles = await GetRolesAsync(user);
        return roles.Count == 0
            ? await AddToRoleAsync(user, UserRoles.Candidate)
            : result;
    }
}
