using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Domain;
using CastingStars.Services.Common;
using CastingStars.Services.Popularity;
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

    public async Task<IReadOnlyList<User>> GetAllAsync(string? search = null)
    {
        var query = _db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));
        }

        return await query.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetTopTalentsAsync(int count = 5) =>
        await _db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRoles.Candidate)
            .OrderByDescending(u => u.Popularity)
            .ThenBy(u => u.FullName)
            .Take(count)
            .ToListAsync();

    public Task<User?> GetProfileAsync(int id) =>
        _db.Users
            .AsNoTracking()
            .Include(u => u.Projects)
            .Include(u => u.OrganizedCastings)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<ServiceResult> ChangeRoleAsync(int userId, string role, int actingAdminId)
    {
        if (!UserRoles.IsValid(role)) return ServiceResult.Failure("Невалидна роля.");
        if (userId == actingAdminId) return ServiceResult.Failure("Не можете да промените собствената си роля.");

        var user = await _db.Users.FindAsync(userId);
        if (user is null) return ServiceResult.Failure("Потребителят не е намерен.");

        user.Role = role;
        await _db.SaveChangesAsync();
        await _popularity.RecalculateAsync(userId);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int userId, int actingAdminId)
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
