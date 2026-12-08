using CastingStars.Data.Constants;

namespace CastingStars.Services.Popularity;

/// <summary>
/// Изчислява метриката Popularity (0..100) според ролята и активността на потребителя.
/// </summary>
public static class PopularityCalculator
{
    public const int Min = 0;
    public const int Max = 100;

    public static int Calculate(string role, PopularityStats stats)
    {
        double score = role switch
        {
            UserRoles.Admin => Max,

            // Кандидат: портфолио + активност в кастинги + резултати от прослушвания.
            UserRoles.Candidate =>
                stats.Projects * 10
                + stats.Applications * 5
                + stats.ApprovedApplications * 15
                + (stats.AverageAuditionScore ?? 0) * 3,

            // Организатор: публикувани кастинги + интерес от кандидати.
            UserRoles.Organizer =>
                stats.OrganizedCastings * 10
                + stats.ReceivedApplications * 3
                + stats.Projects * 5,

            _ => 0
        };

        return Math.Clamp((int)Math.Round(score), Min, Max);
    }
}
