namespace CastingStars.Services.Popularity;

/// <summary>Агрегирана активност на потребител, върху която се изчислява Popularity.</summary>
public record PopularityStats(
    int Projects,
    int Applications,
    int ApprovedApplications,
    double? AverageAuditionScore,
    int OrganizedCastings,
    int ReceivedApplications);
