using CastingStars.Data;
using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Services.Common;
using CastingStars.Services.Popularity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Users;

public class UserService : IUserService
{
    private readonly CastingStarsDbContext _db;
    private readonly IPopularityService _popularity;

    public UserService(CastingStarsDbContext db, IPopularityService popularity)
    {
        _db = db;
        _popularity = popularity;
    }

    public async Task<IReadOnlyList<UserWithRole>> GetAllAsync(string? search = null)
    {
        var query = _db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) || u.Email!.Contains(term));
        }

        var users = await query.ToListAsync();
        var roles = await _db.GetRolesAsync(users.Select(u => u.Id));

        return users
            .Select(u => new UserWithRole(u, roles.GetValueOrDefault(u.Id, string.Empty)))
            .OrderBy(u => u.Role)
            .ThenBy(u => u.User.FullName)
            .ToList();
    }

    public async Task<IReadOnlyList<ApplicationUser>> GetTopTalentsAsync(int count = 5)
    {
        var candidateIds = _db.UserIdsInRole(UserRoles.Candidate);
        return await _db.Users
            .AsNoTracking()
            .Where(u => candidateIds.Contains(u.Id))
            .OrderByDescending(u => u.Popularity)
            .ThenBy(u => u.FullName)
            .Take(count)
            .ToListAsync();
    }

    public Task<ApplicationUser?> GetByIdAsync(string id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<UserWithRole?> GetProfileAsync(string id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Projects)
            .Include(u => u.OrganizedCastings)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return null;

        return new UserWithRole(user, await _db.GetRoleAsync(id) ?? string.Empty);
    }

    public async Task<ServiceResult> UpdateProfileAsync(string userId, string fullName, string bio, string profilePictureUrl)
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

    public async Task<ServiceResult> ChangeRoleAsync(string userId, string role, string actingAdminId)
    {
        if (!UserRoles.IsValid(role)) return ServiceResult.Failure("Невалидна роля.");
        if (userId == actingAdminId) return ServiceResult.Failure("Не можете да промените собствената си роля.");

        var user = await _db.Users.FindAsync(userId);
        if (user is null) return ServiceResult.Failure("Потребителят не е намерен.");

        var newRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == role);
        if (newRole is null) return ServiceResult.Failure("Ролята не съществува.");

        // Every user has exactly one role: replace the current one.
        var currentRoles = await _db.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();
        _db.UserRoles.RemoveRange(currentRoles);
        _db.UserRoles.Add(new IdentityUserRole<string> { UserId = userId, RoleId = newRole.Id });

        // A new security stamp makes Identity refresh the user's sign-in cookie (and its role claims).
        user.SecurityStamp = Guid.NewGuid().ToString();
        await _db.SaveChangesAsync();

        await _popularity.RecalculateAsync(userId);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(string userId, string actingAdminId)
    {
        if (userId == actingAdminId) return ServiceResult.Failure("Не можете да изтриете собствения си акаунт.");

        var user = await _db.Users.FindAsync(userId);
        if (user is null) return ServiceResult.Failure("Потребителят не е намерен.");

        // Кандидатурите са с Restrict към потребителя, затова се изтриват изрично.
        var applications = await _db.Applications.Where(a => a.CandidateId == userId).ToListAsync();
        _db.Applications.RemoveRange(applications);
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }
}
