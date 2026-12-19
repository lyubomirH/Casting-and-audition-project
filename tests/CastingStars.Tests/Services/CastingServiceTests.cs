using CastingStars.Data.Constants;
using CastingStars.Services.Castings;
using CastingStars.Services.Models;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class CastingServiceTests
{
    private readonly FixedTimeProvider _time = new(TestDb.Now);

    private static CastingInput Input(DateTime deadline, string title = "Роля") =>
        new(title, "Описание на ролята", "Изисквания", "София", deadline);

    [Fact]
    public async Task Create_SavesCasting_ForFutureDeadline()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var service = new CastingService(db, _time);

        var result = await service.CreateAsync(organizer.Id, Input(TestDb.Now.AddDays(5)));

        Assert.True(result.Succeeded);
        Assert.Equal(organizer.Id, result.Value!.OrganizerId);
        Assert.Equal(TestDb.Now, result.Value.CreatedOn);
    }

    [Fact]
    public async Task Create_Fails_ForPastDeadline_OrMissingFields()
    {
        using var db = TestDb.Create();
        var service = new CastingService(db, _time);

        Assert.False((await service.CreateAsync("user-1", Input(TestDb.Now.AddDays(-1)))).Succeeded);
        Assert.False((await service.CreateAsync("user-1", Input(TestDb.Now.AddDays(1), title: ""))).Succeeded);
        Assert.False((await service.CreateAsync("user-1", Input(TestDb.Now.AddDays(1)) with { Description = " " })).Succeeded);
    }

    [Fact]
    public async Task GetAll_FiltersBySearch_AndOpenOnly()
    {
        using var db = TestDb.Create();
        var organizer = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(3), "Танцьори за клип");
        await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(-3), "Стар кастинг: Танцьори");
        await TestDb.AddCastingAsync(db, organizer.Id, TestDb.Now.AddDays(10), "Актьор за филм");
        var service = new CastingService(db, _time);

        Assert.Equal(3, (await service.GetAllAsync()).Count);
        Assert.Equal(2, (await service.GetAllAsync(onlyOpen: true)).Count);
        Assert.Equal(2, (await service.GetAllAsync("Танц")).Count);
        Assert.Single(await service.GetAllAsync("Танц", onlyOpen: true));
        Assert.Equal(3, (await service.GetByOrganizerAsync(organizer.Id)).Count);
    }

    [Fact]
    public async Task Update_OnlyOwnerOrAdmin()
    {
        using var db = TestDb.Create();
        var owner = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var other = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var casting = await TestDb.AddCastingAsync(db, owner.Id, TestDb.Now.AddDays(3));
        var service = new CastingService(db, _time);
        var input = Input(TestDb.Now.AddDays(7), "Ново заглавие");

        Assert.False((await service.UpdateAsync(casting.Id, other.Id, false, input)).Succeeded);
        Assert.False((await service.UpdateAsync(casting.Id, owner.Id, false, input with { Title = "" })).Succeeded);
        Assert.True((await service.UpdateAsync(casting.Id, owner.Id, false, input)).Succeeded);
        Assert.True((await service.UpdateAsync(casting.Id, other.Id, true, input)).Succeeded);
        Assert.False((await service.UpdateAsync(999, owner.Id, false, input)).Succeeded);
        Assert.Equal("Ново заглавие", (await service.GetByIdAsync(casting.Id))!.Title);
    }

    [Fact]
    public async Task Delete_OnlyOwnerOrAdmin()
    {
        using var db = TestDb.Create();
        var owner = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var other = await TestDb.AddUserAsync(db, UserRoles.Organizer);
        var c1 = await TestDb.AddCastingAsync(db, owner.Id, TestDb.Now.AddDays(3));
        var c2 = await TestDb.AddCastingAsync(db, owner.Id, TestDb.Now.AddDays(3));
        var service = new CastingService(db, _time);

        Assert.False((await service.DeleteAsync(c1.Id, other.Id, false)).Succeeded);
        Assert.True((await service.DeleteAsync(c1.Id, owner.Id, false)).Succeeded);
        Assert.True((await service.DeleteAsync(c2.Id, other.Id, true)).Succeeded);
        Assert.False((await service.DeleteAsync(c2.Id, owner.Id, false)).Succeeded);
        Assert.Empty(await service.GetAllAsync());
    }
}
