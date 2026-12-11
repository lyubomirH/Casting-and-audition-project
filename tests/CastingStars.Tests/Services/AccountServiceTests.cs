using CastingStars.Data.Constants;
using CastingStars.Domain.Security;
using CastingStars.Services.Accounts;
using CastingStars.Tests.Infrastructure;

namespace CastingStars.Tests.Services;

public class AccountServiceTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public async Task Register_CreatesUserWithHashedPassword_AndNormalizedEmail()
    {
        using var db = TestDb.Create();
        var service = new AccountService(db, _hasher);

        var result = await service.RegisterAsync("  Иван Петров ", " Ivan@Test.Local ", "Secret1", UserRoles.Candidate);

        Assert.True(result.Succeeded);
        Assert.Equal("ivan@test.local", result.Value!.Email);
        Assert.Equal("Иван Петров", result.Value.FullName);
        Assert.NotEqual("Secret1", result.Value.PasswordHash);
        Assert.True(_hasher.Verify("Secret1", result.Value.PasswordHash));
    }

    [Fact]
    public async Task Register_Fails_WhenEmailAlreadyExists_CaseInsensitive()
    {
        using var db = TestDb.Create();
        var service = new AccountService(db, _hasher);
        await service.RegisterAsync("A", "a@test.local", "Secret1", UserRoles.Candidate);

        var result = await service.RegisterAsync("B", "A@TEST.local", "Secret1", UserRoles.Organizer);

        Assert.False(result.Succeeded);
    }

    [Theory]
    [InlineData(UserRoles.Admin)]
    [InlineData("Hacker")]
    public async Task Register_Fails_ForNotAllowedRole(string role)
    {
        using var db = TestDb.Create();
        var result = await new AccountService(db, _hasher).RegisterAsync("A", "a@test.local", "Secret1", role);
        Assert.False(result.Succeeded);
    }

    [Theory]
    [InlineData("", "a@test.local", "Secret1")]
    [InlineData("A", "", "Secret1")]
    [InlineData("A", "a@test.local", "123")]
    public async Task Register_Fails_ForInvalidInput(string name, string email, string password)
    {
        using var db = TestDb.Create();
        var result = await new AccountService(db, _hasher).RegisterAsync(name, email, password, UserRoles.Candidate);
        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task ValidateCredentials_ReturnsUser_OnlyForCorrectPassword()
    {
        using var db = TestDb.Create();
        var service = new AccountService(db, _hasher);
        await service.RegisterAsync("A", "a@test.local", "Secret1", UserRoles.Candidate);

        Assert.NotNull(await service.ValidateCredentialsAsync("A@test.local", "Secret1"));
        Assert.Null(await service.ValidateCredentialsAsync("a@test.local", "wrong"));
        Assert.Null(await service.ValidateCredentialsAsync("missing@test.local", "Secret1"));
        Assert.Null(await service.ValidateCredentialsAsync("", ""));
    }

    [Fact]
    public async Task UpdateProfile_SavesChanges()
    {
        using var db = TestDb.Create();
        var user = await TestDb.AddUserAsync(db, UserRoles.Candidate);
        var service = new AccountService(db, _hasher);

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
        var service = new AccountService(db, _hasher);

        Assert.False((await service.UpdateProfileAsync(user.Id, "A", "", "javascript:alert(1)")).Succeeded);
        Assert.False((await service.UpdateProfileAsync(user.Id, " ", "", "")).Succeeded);
        Assert.False((await service.UpdateProfileAsync(999, "A", "", "")).Succeeded);
    }
}
