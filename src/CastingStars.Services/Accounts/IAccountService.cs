using CastingStars.Data.Entities;
using CastingStars.Services.Common;

namespace CastingStars.Services.Accounts;

public interface IAccountService
{
    Task<ServiceResult<User>> RegisterAsync(string fullName, string email, string password, string role);
    Task<User?> ValidateCredentialsAsync(string email, string password);
    Task<User?> GetByIdAsync(int id);
    Task<ServiceResult> UpdateProfileAsync(int userId, string fullName, string bio, string profilePictureUrl);
}
