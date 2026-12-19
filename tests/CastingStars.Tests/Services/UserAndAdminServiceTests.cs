using CastingStars.Data.Constants;
using CastingStars.Services.Admin;
using CastingStars.Services.Popularity;
using CastingStars.Services.Users;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class UserAndAdminServiceTests
{
    [Fact]
    public async Task ChangeRole_ValidatesRoleAndSelfChange()
    {
        using var db = TestDb.Create();
        var admin = await TestDb.AddUserAsync(db, UserRoles.Admin);
        var user = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new UserService(db, new PopularityService(db));

        Assert.False((await service.ChangeRoleAsync(user.Id, "SuperUser", admin.Id)).Succeeded);
        Assert.False((await service.ChangeRoleAsync(admin.Id, UserRoles.Candidate, admin.Id)).Succeeded);
        Assert.False((await service.ChangeRoleAsync("missing-user", UserRoles.Organizer, admin.Id)).Succeeded);
        Assert.True((await service.ChangeRoleAsync(user.Id, UserRoles.Organizer, admin.Id)).Succeeded);
        Assert.Equal(UserRoles.Organizer, (await service.GetProfileAsync(user.Id))!.Role);
    }

    [Fact]
    public async Task Delete_RemovesUserAndApplications_ButNotSelf()
    {
        using var db = TestDb.Create();
        var admin = await TestDb.AddUserAsync(db, UserRoles.Admin);
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var casting = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(1));
        await TestDb.AddApplicationAsync(db, casting.Id, candidate.Id);
        var service = new UserService(db, new PopularityService(db));

        Assert.False((await service.DeleteAsync(admin.Id, admin.Id)).Succeeded);
        Assert.False((await service.DeleteAsync("missing-user", admin.Id)).Succeeded);
        Assert.True((await service.DeleteAsync(candidate.Id, admin.Id)).Succeeded);
        Assert.Empty(db.Applications);
        Assert.Equal(2, (await service.GetAllAsync()).Count);
    }

    [Fact]
    public async Task GetAll_Search_And_TopTalents()
    {
        using var db = TestDb.Create();
        var a = await TestDb.AddUserAsync(db, UserRoles.Candidate, "maria@test.local");
        var b = await TestDb.AddUserAsync(db, UserRoles.Candidate, "ivan@test.local");
        await TestDb.AddUserAsync(db, UserRoles.Organizer, "org@test.local");
        a.Popularity = 30;
        b.Popularity = 70;
        await db.SaveChangesAsync();
        var service = new UserService(db, new PopularityService(db));

        Assert.Single(await service.GetAllAsync("maria"));
        var top = await service.GetTopTalentsAsync(5);
        Assert.Equal(2, top.Count);
        Assert.Equal(b.Id, top[0].Id);
    }

    [Fact]
    public async Task Statistics_AndRecalculateAll()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var candidate = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var open = await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(1));
        await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(-1));
        await TestDb.AddApplicationAsync(db, open.Id, candidate.Id);
        var service = new AdminService(db, new PopularityService(db), new FixedTimeProvider(TestDb.Now));

        var stats = await service.GetStatisticsAsync();
        Assert.Equal(new PlatformStatistics(2, 1, 1, 2, 1, 1, 1, 0, 0), stats);

        Assert.Equal(2, await service.RecalculateAllPopularityAsync());
        // 2 кастинга (20) + 1 получена кандидатура (3) = 23
        Assert.Equal(23, (await db.Users.FindAsync(organizer.Id))!.Popularity);
        Assert.Equal(5, (await db.Users.FindAsync(candidate.Id))!.Popularity);
    }

    [Fact]
    public async Task Recalculate_ReturnsZero_ForMissingUser()
    {
        using var db = TestDb.Create();
        Assert.Equal(0, await new PopularityService(db).RecalculateAsync("missing-user"));
    }

    [Fact]
    public async Task UpdateProfile_SavesChanges()
    {
        using var db = TestDb.Create();
        var user = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new UserService(db, new PopularityService(db));

        var result = await service.UpdateProfileAsync(user.Id, "Ново Име", "Био", "https://img.local/a.png");

        Assert.True(result.Succeeded);
        var updated = await service.GetByIdAsync(user.Id);
        Assert.Equal("Ново Име", updated!.FullName);
        Assert.Equal("Био", updated.Bio);
    }

    [Fact]
    public async Task UpdateProfile_RejectsJavascriptUrl_EmptyName_AndMissingUser()
    {
        using var db = TestDb.Create();
        var user = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new UserService(db, new PopularityService(db));

        Assert.False((await service.UpdateProfileAsync(user.Id, "A", "", "javascript:alert(1)")).Succeeded);
        Assert.False((await service.UpdateProfileAsync(user.Id, " ", "", "")).Succeeded);
        Assert.False((await service.UpdateProfileAsync("missing-user", "A", "", "")).Succeeded);
    }

    [Fact]
    public async Task GetAll_ReturnsUsersWithTheirIdentityRoles()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer, "org@test.local");
        await TestDb.AddUserAsync(db, UserRoles.Candidate, "cand@test.local");

        var all = await new UserService(db, new PopularityService(db)).GetAllAsync();

        Assert.Equal(2, all.Count);
        Assert.Equal(UserRoles.Organizer, all.Single(u => u.User.Id == organizer.Id).Role);
    }
}
