using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Domain;
using CastingStars.Domain.Security;
using CastingStars.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Accounts;

public class AccountService : IAccountService
{
    public const int MinPasswordLength = 6;

    private readonly CastingStarsDbContext _db;
    private readonly IPasswordHasher _hasher;

    public AccountService(CastingStarsDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<ServiceResult<User>> RegisterAsync(string fullName, string email, string password, string role)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return ServiceResult<User>.Failure("Името е задължително.");
        if (string.IsNullOrWhiteSpace(email))
            return ServiceResult<User>.Failure("Имейлът е задължителен.");
        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
            return ServiceResult<User>.Failure($"Паролата трябва да е поне {MinPasswordLength} символа.");

        // При регистрация може да се избере само Кандидат или Организатор.
        if (role != UserRoles.Candidate && role != UserRoles.Organizer)
            return ServiceResult<User>.Failure("Невалидна роля.");

        var normalizedEmail = NormalizeEmail(email);
        if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail))
            return ServiceResult<User>.Failure("Вече съществува потребител с този имейл.");

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _hasher.Hash(password),
            Role = role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return ServiceResult<User>.Success(user);
    }

    public async Task<User?> ValidateCredentialsAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return null;

        var normalizedEmail = NormalizeEmail(email);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        if (user is null) return null;

        return _hasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public Task<User?> GetByIdAsync(int id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<ServiceResult> UpdateProfileAsync(int userId, string fullName, string bio, string profilePictureUrl)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return ServiceResult.Failure("Името е задължително.");
        if (!UrlValidator.IsSafeOrEmpty(profilePictureUrl))
            return ServiceResult.Failure("Снимката трябва да е валиден http/https адрес.");

        var user = await _db.Users.FindAsync(userId);
        if (user is null) return ServiceResult.Failure("Потребителят не е намерен.");

        user.FullName = fullName.Trim();
        user.Bio = bio?.Trim() ?? string.Empty;
        user.ProfilePictureUrl = profilePictureUrl?.Trim() ?? string.Empty;
        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
