namespace CastingStars.Data.Constants;

/// <summary>Възможни статуси на кандидатура.</summary>
public static class ApplicationStatuses
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";

    public static readonly IReadOnlyList<string> All = new[] { Pending, Approved, Rejected };
}
