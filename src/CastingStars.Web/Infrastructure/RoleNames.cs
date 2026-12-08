using CastingStars.Data.Constants;

namespace CastingStars.Web.Infrastructure;

/// <summary>Комбинации от роли за [Authorize(Roles = ...)].</summary>
public static class RoleNames
{
    public const string OrganizerOrAdmin = UserRoles.Organizer + "," + UserRoles.Admin;
    public const string CandidateOrOrganizer = UserRoles.Candidate + "," + UserRoles.Organizer;

    /// <summary>Превод на ролята за показване в интерфейса.</summary>
    public static string ToDisplay(string role) => role switch
    {
        UserRoles.Candidate => "Кандидат",
        UserRoles.Organizer => "Организатор",
        UserRoles.Admin => "Администратор",
        _ => role
    };
}
