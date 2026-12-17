namespace CastingStars.Data.Constants;

/// <summary>Names of the user roles in the system.</summary>
public static class UserRoles
{
    public const string Candidate = "Candidate";
    public const string Organizer = "Organizer";
    public const string Admin = "Admin";

    public static readonly IReadOnlyList<string> All = new[] { Candidate, Organizer, Admin };

    public static bool IsValid(string? role) => role is not null && All.Contains(role);
}
