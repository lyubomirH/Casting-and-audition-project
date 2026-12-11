using CastingStars.Data.Constants;
using CastingStars.Domain;
using CastingStars.Services.Applications;
using CastingStars.Services.Popularity;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class ApplicationServiceTests
{
    private readonly FixedTimeProvider _time = new(TestDb.Now);

    private ApplicationService CreateService(CastingStarsDbContext db) =>
        new(db, new PopularityService(db), _time);

    [Fact]
    public async Task Apply_CreatesPendingApplication_AndUpdatesPopularity()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));

        var result = await CreateService(db).ApplyAsync(casting.Id, candidate.Id, " Писмо ");

        Assert.True(result.Succeeded);
        Assert.Equal(ApplicationStatuses.Pending, result.Value!.Status);
        Assert.Equal("Писмо", result.Value.CoverLetter);
        Assert.Equal(5, (await db.Users.FindAsync(candidate.Id))!.Popularity);
        // 1 кастинг (10) + 1 получена кандидатура (3) = 13
        Assert.Equal(13, (await db.Users.FindAsync(organizer.Id))!.Popularity);
    }

    [Fact]
    public async Task Apply_Fails_ForDuplicateClosedOwnOrMissingCasting()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var open = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));
        var closed = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(-1));
        var service = CreateService(db);

        Assert.True((await service.ApplyAsync(open.Id, candidate.Id, "1")).Succeeded);
        Assert.False((await service.ApplyAsync(open.Id, candidate.Id, "2")).Succeeded);
        Assert.False((await service.ApplyAsync(closed.Id, candidate.Id, "3")).Succeeded);
        Assert.False((await service.ApplyAsync(open.Id, organizer.Id, "4")).Succeeded);
        Assert.False((await service.ApplyAsync(999, candidate.Id, "5")).Succeeded);
    }

    [Fact]
    public async Task GetByCasting_OnlyForOwnerOrAdmin()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));
        await TestDb.AddApplicationAsync(db, casting.Id, candidate.Id);
        var service = CreateService(db);

        Assert.Single((await service.GetByCastingAsync(casting.Id, organizer.Id, false)).Value!);
        Assert.False((await service.GetByCastingAsync(casting.Id, candidate.Id, false)).Succeeded);
        Assert.True((await service.GetByCastingAsync(casting.Id, candidate.Id, true)).Succeeded);
        Assert.False((await service.GetByCastingAsync(999, organizer.Id, true)).Succeeded);
        Assert.Single(await service.GetByCandidateAsync(candidate.Id));
    }

    [Fact]
    public async Task ChangeStatus_ValidatesStatusAndPermissions()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));
        var application = await TestDb.AddApplicationAsync(db, casting.Id, candidate.Id);
        var service = CreateService(db);

        Assert.False((await service.ChangeStatusAsync(application.Id, organizer.Id, false, "Maybe")).Succeeded);
        Assert.False((await service.ChangeStatusAsync(application.Id, candidate.Id, false, ApplicationStatuses.Approved)).Succeeded);
        Assert.False((await service.ChangeStatusAsync(999, organizer.Id, false, ApplicationStatuses.Approved)).Succeeded);
        Assert.True((await service.ChangeStatusAsync(application.Id, organizer.Id, false, ApplicationStatuses.Approved)).Succeeded);

        var updated = await service.GetByIdAsync(application.Id);
        Assert.Equal(ApplicationStatuses.Approved, updated!.Status);
        // 1 кандидатура (5) + 1 одобрена (15) = 20
        Assert.Equal(20, updated.Candidate!.Popularity);
    }

    [Fact]
    public async Task Withdraw_OnlyOwnPendingApplication()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var other = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(2));
        var pending = await TestDb.AddApplicationAsync(db, casting.Id, candidate.Id);
        var approved = await TestDb.AddApplicationAsync(db, casting.Id, other.Id, ApplicationStatuses.Approved);
        var service = CreateService(db);

        Assert.False((await service.WithdrawAsync(pending.Id, other.Id)).Succeeded);
        Assert.False((await service.WithdrawAsync(approved.Id, other.Id)).Succeeded);
        Assert.False((await service.WithdrawAsync(999, candidate.Id)).Succeeded);
        Assert.True((await service.WithdrawAsync(pending.Id, candidate.Id)).Succeeded);
        Assert.Null(await service.GetByIdAsync(pending.Id));
    }
}
