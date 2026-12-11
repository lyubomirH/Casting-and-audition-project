using CastingStars.Data.Constants;
using CastingStars.Services.Popularity;

namespace CastingStars.Tests.Services;

public class PopularityCalculatorTests
{
    private static PopularityStats Stats(int projects = 0, int apps = 0, int approved = 0, double? avg = null, int castings = 0, int received = 0) =>
        new(projects, apps, approved, avg, castings, received);

    [Fact]
    public void Candidate_WithNoActivity_IsZero() =>
        Assert.Equal(0, PopularityCalculator.Calculate(UserRoles.Candidate, Stats()));

    [Fact]
    public void Candidate_ScoreCombinesProjectsApplicationsAndAuditions()
    {
        // 1*10 + 1*5 + 1*15 + 9*3 = 57
        var score = PopularityCalculator.Calculate(UserRoles.Candidate, Stats(projects: 1, apps: 1, approved: 1, avg: 9));
        Assert.Equal(57, score);
    }

    [Fact]
    public void Organizer_ScoreUsesCastingsAndReceivedApplications()
    {
        // 2*10 + 5*3 + 1*5 = 40
        var score = PopularityCalculator.Calculate(UserRoles.Organizer, Stats(projects: 1, castings: 2, received: 5));
        Assert.Equal(40, score);
    }

    [Fact]
    public void Admin_IsAlwaysMax() =>
        Assert.Equal(100, PopularityCalculator.Calculate(UserRoles.Admin, Stats()));

    [Fact]
    public void Score_IsClampedTo100() =>
        Assert.Equal(100, PopularityCalculator.Calculate(UserRoles.Candidate, Stats(projects: 50, apps: 50)));

    [Fact]
    public void UnknownRole_IsZero() =>
        Assert.Equal(0, PopularityCalculator.Calculate("Guest", Stats(projects: 5)));
}
