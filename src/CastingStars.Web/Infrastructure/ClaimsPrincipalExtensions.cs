using System.Security.Claims;
using CastingStars.Data.Constants;

namespace CastingStars.Web.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id на текущия потребител (празен низ, ако не е влязъл).</summary>
    public static string GetUserId(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Admin);
    public static bool IsOrganizer(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Organizer);
    public static bool IsCandidate(this ClaimsPrincipal user) => user.IsInRole(UserRoles.Candidate);
}
