using CastingStars.Data;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Users;

/// <summary>Queries over the ASP.NET Core Identity role tables (AspNetRoles / AspNetUserRoles).</summary>
public static class UserRoleQueries
{
    /// <summary>Ids of all users in the given role.</summary>
    public static IQueryable<string> UserIdsInRole(this CastingStarsDbContext db, string role) =>
        from userRole in db.UserRoles
        join r in db.Roles on userRole.RoleId equals r.Id
        where r.Name == role
        select userRole.UserId;

    /// <summary>The role of a user, or null if the user has no role.</summary>
    public static Task<string?> GetRoleAsync(this CastingStarsDbContext db, string userId) =>
        (from userRole in db.UserRoles
         join r in db.Roles on userRole.RoleId equals r.Id
         where userRole.UserId == userId
         select r.Name)
        .FirstOrDefaultAsync();

    /// <summary>Role of each of the given users (users without a role are missing from the result).</summary>
    public static async Task<Dictionary<string, string>> GetRolesAsync(this CastingStarsDbContext db, IEnumerable<string> userIds)
    {
        var ids = userIds.ToList();
        var pairs = await (from userRole in db.UserRoles
                           join r in db.Roles on userRole.RoleId equals r.Id
                           where ids.Contains(userRole.UserId)
                           select new { userRole.UserId, r.Name })
            .ToListAsync();

        return pairs
            .GroupBy(p => p.UserId)
            .ToDictionary(g => g.Key, g => g.First().Name ?? string.Empty);
    }
}
