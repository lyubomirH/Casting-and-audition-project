using System.Security.Claims;
using CastingStars.Data.Constants;

namespace CastingStars.Web.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id на текущия потребител (0, ако не е влязъл).</summary>
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Admin);
    public static bool IsOrganizer(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Organizer);
    public static bool IsCandidate(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Candidate);
}
