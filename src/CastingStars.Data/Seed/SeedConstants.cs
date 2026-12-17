namespace CastingStars.Data.Seed;

/// <summary>
/// Fixed identifiers of the seeded records. HasData requires stable keys,
/// otherwise every new migration would delete and re-insert the seed data.
/// </summary>
public static class SeedConstants
{
    /// <summary>Password of all demo accounts.</summary>
    public const string DemoPassword = "Demo123!";

    /// <summary>ASP.NET Core Identity (V3, PBKDF2-HMAC-SHA512) hash of <see cref="DemoPassword"/>.</summary>
    public const string DemoPasswordHash =
        "AQAAAAIAAYagAAAAEJObRZxfHooUC479LSrN0O/zXF8ihV9DRlINhK0TDQqU7uwfj0sHeXO4O2EZToWlqg==";

    public const string CandidateRoleId = "c92039c8-58ca-42ba-bd8d-e1e2daee33ab";
    public const string OrganizerRoleId = "3d2f8347-cabb-40f9-8ac3-aa2272dceda7";
    public const string AdminRoleId = "0cd08130-9a74-4b1d-b2bd-e6b68514b9a0";

    public const string AdminUserId = "c08e05c7-deeb-4628-b80d-2a6bc6619c3f";
    public const string OrganizerUserId = "f00faed8-46f6-4e03-9b05-1f4f56d276fb";
    public const string CandidateUserId = "490dcc87-cf19-46ea-bdd6-040f97f185b5";

    public const string AdminEmail = "admin@castingstars.local";
    public const string OrganizerEmail = "organizer@castingstars.local";
    public const string CandidateEmail = "candidate@castingstars.local";

    public static readonly DateTime SeedDate = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
}
