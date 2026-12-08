using CastingStars.Data.Entities;
using CastingStars.Services.Common;

namespace CastingStars.Services.Users;

/// <summary>Операции с потребители (профили и администрация).</summary>
public interface IUserService
{
    Task<IReadOnlyList<User>> GetAllAsync(string? search = null);
    Task<IReadOnlyList<User>> GetTopTalentsAsync(int count = 5);
    Task<User?> GetProfileAsync(int id);
    Task<ServiceResult> ChangeRoleAsync(int userId, string role, int actingAdminId);
    Task<ServiceResult> DeleteAsync(int userId, int actingAdminId);
}
