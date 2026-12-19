using CastingStars.Data.Constants;
using CastingStars.Data;
using CastingStars.Services.Auditions;
using CastingStars.Services.Models;
using CastingStars.Services.Popularity;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class AuditionServiceTests
{
    private readonly FixedTimeProvider _time = new(TestDb.Now);

    private record Setup(CastingStarsDbContext Db, AuditionService Service, string OrganizerId, string CandidateId, int ApplicationId);

    private async Task<Setup> SetupAsync(string status)
    {
        var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));
        var application = await TestDb.AddApplicationAsync(db, casting.Id, candidate.Id, status);
        return new Setup(db, new AuditionService(db, new PopularityService(db), _time), organizer.Id, candidate.Id, application.Id);
    }

    private static AuditionInput Input(DateTime when, string location = "Зала 1") => new(when, location, "Бележка");

    [Fact]
    public async Task Schedule_Succeeds_ForApprovedApplication()
    {
        var s = await SetupAsync(ApplicationStatuses.Approved);
        using var _ = s.Db;

        var result = await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(5)));

        Assert.True(result.Succeeded);
        Assert.Single(await s.Service.GetForCandidateAsync(s.CandidateId));
        Assert.Single(await s.Service.GetForOrganizerAsync(s.OrganizerId));
        Assert.Single(await s.Service.GetAllAsync());
    }

    [Fact]
    public async Task Schedule_Fails_ForPendingApplication()
    {
        var s = await SetupAsync(ApplicationStatuses.Pending);
        using var _ = s.Db;

        Assert.False((await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(5)))).Succeeded);
    }

    [Fact]
    public async Task Schedule_Fails_ForDuplicatePastDateMissingLocationOrStranger()
    {
        var s = await SetupAsync(ApplicationStatuses.Approved);
        using var _ = s.Db;

        Assert.False((await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(-1)))).Succeeded);
        Assert.False((await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(1), " "))).Succeeded);
        Assert.False((await s.Service.ScheduleAsync(s.ApplicationId, s.CandidateId, false, Input(TestDb.Now.AddDays(1)))).Succeeded);
        Assert.False((await s.Service.ScheduleAsync(999, s.OrganizerId, false, Input(TestDb.Now.AddDays(1)))).Succeeded);
        Assert.True((await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(1)))).Succeeded);
        Assert.False((await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(2)))).Succeeded);
    }

    [Fact]
    public async Task Evaluate_SavesScore_AndRecalculatesPopularity()
    {
        var s = await SetupAsync(ApplicationStatuses.Approved);
        using var _ = s.Db;
        var audition = (await s.Service.ScheduleAsync(s.ApplicationId, s.OrganizerId, false, Input(TestDb.Now.AddDays(1)))).Value!;

        Assert.False((await s.Service.EvaluateAsync(audition.Id, s.OrganizerId, false, 0, "")).Succeeded);
        Assert.False((await s.Service.EvaluateAsync(audition.Id, s.OrganizerId, false, 11, "")).Succeeded);
        Assert.False((await s.Service.EvaluateAsync(audition.Id, s.CandidateId, false, 5, "")).Succeeded);
        Assert.False((await s.Service.EvaluateAsync(999, s.OrganizerId, false, 5, "")).Succeeded);
        Assert.True((await s.Service.EvaluateAsync(audition.Id, s.OrganizerId, false, 8, " Браво ")).Succeeded);

        var saved = await s.Service.GetByIdAsync(audition.Id);
        Assert.Equal(8, saved!.Score);
        Assert.Equal("Браво", saved.Feedback);
        // 1 кандидатура (5) + 1 одобрена (15) + средна оценка 8 * 3 (24) = 44
        Assert.Equal(44, (await s.Db.Users.FindAsync(s.CandidateId))!.Popularity);
    }
}
