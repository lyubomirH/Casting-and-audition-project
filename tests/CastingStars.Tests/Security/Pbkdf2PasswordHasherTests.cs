using CastingStars.Domain.Security;

namespace CastingStars.Tests.Security;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Verify_ReturnsTrue_ForCorrectPassword()
    {
        var hash = _hasher.Hash("Secret123!");
        Assert.True(_hasher.Verify("Secret123!", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForWrongPassword()
    {
        var hash = _hasher.Hash("Secret123!");
        Assert.False(_hasher.Verify("secret123!", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        Assert.NotEqual(_hasher.Hash("same"), _hasher.Hash("same"));
    }

    [Fact]
    public void Hash_DoesNotContainPlainPassword()
    {
        Assert.DoesNotContain("Secret123!", _hasher.Hash("Secret123!"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("SEED_HASH")]
    [InlineData("abc.def")]
    [InlineData("100.not-base64!.zzz")]
    public void Verify_ReturnsFalse_ForMalformedHash(string hash)
    {
        Assert.False(_hasher.Verify("Secret123!", hash));
    }

    [Fact]
    public void Hash_Throws_ForEmptyPassword()
    {
        Assert.ThrowsAny<ArgumentException>(() => _hasher.Hash(""));
    }
}
