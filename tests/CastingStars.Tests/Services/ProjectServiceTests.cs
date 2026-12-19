using CastingStars.Data.Constants;
using CastingStars.Services.Models;
using CastingStars.Services.Popularity;
using CastingStars.Services.Projects;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class ProjectServiceTests
{
    private readonly FixedTimeProvider _time = new(TestDb.Now);

    private static readonly ProjectInput Valid = new("Монолог", "Видео от постановка", "https://youtube.com/watch?v=1");

    [Fact]
    public async Task Create_AddsProject_AndIncreasesPopularity()
    {
        using var db = TestDb.Create();
        var owner = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new ProjectService(db, new PopularityService(db), _time);

        var result = await service.CreateAsync(owner.Id, Valid);

        Assert.True(result.Succeeded);
        Assert.Single(await service.GetByOwnerAsync(owner.Id));
        Assert.Single(await service.GetLatestAsync());
        Assert.Equal(10, (await db.Users.FindAsync(owner.Id))!.Popularity);
    }

    [Fact]
    public async Task Create_Fails_ForUnsafeUrlOrMissingFields()
    {
        using var db = TestDb.Create();
        var service = new ProjectService(db, new PopularityService(db), _time);

        Assert.False((await service.CreateAsync("user-1", Valid with { MediaUrl = "javascript:alert(1)" })).Succeeded);
        Assert.False((await service.CreateAsync("user-1", Valid with { Title = "" })).Succeeded);
        Assert.False((await service.CreateAsync("user-1", Valid with { Description = "" })).Succeeded);
    }

    [Fact]
    public async Task UpdateAndDelete_OnlyOwnerOrAdmin()
    {
        using var db = TestDb.Create();
        var owner = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var other = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new ProjectService(db, new PopularityService(db), _time);
        var project = (await service.CreateAsync(owner.Id, Valid)).Value!;

        Assert.False((await service.UpdateAsync(project.Id, other.Id, false, Valid with { Title = "X" })).Succeeded);
        Assert.False((await service.UpdateAsync(project.Id, owner.Id, false, Valid with { Title = "" })).Succeeded);
        Assert.True((await service.UpdateAsync(project.Id, owner.Id, false, Valid with { Title = "Нов" })).Succeeded);
        Assert.Equal("Нов", (await service.GetByIdAsync(project.Id))!.Title);
        Assert.False((await service.UpdateAsync(999, owner.Id, false, Valid)).Succeeded);

        Assert.False((await service.DeleteAsync(project.Id, other.Id, false)).Succeeded);
        Assert.True((await service.DeleteAsync(project.Id, other.Id, true)).Succeeded);
        Assert.False((await service.DeleteAsync(project.Id, owner.Id, false)).Succeeded);
        Assert.Equal(0, (await db.Users.FindAsync(owner.Id))!.Popularity);
    }
}
