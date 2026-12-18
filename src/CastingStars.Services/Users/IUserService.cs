using CastingStars.Data.Entities;
using CastingStars.Services.Common;

namespace CastingStars.Services.Users;

/// <summary>Операции с потребители (профили и администрация).</summary>
public interface IUserService
{
    Task<IReadOnlyList<UserWithRole>> GetAllAsync(string? search = null);
    Task<IReadOnlyList<ApplicationUser>> GetTopTalentsAsync(int count = 5);
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<UserWithRole?> GetProfileAsync(string id);
    Task<ServiceResult> UpdateProfileAsync(string userId, string fullName, string bio, string profilePictureUrl);
    Task<ServiceResult> ChangeRoleAsync(string userId, string role, string actingAdminId);
    Task<ServiceResult> DeleteAsync(string userId, string actingAdminId);
}
