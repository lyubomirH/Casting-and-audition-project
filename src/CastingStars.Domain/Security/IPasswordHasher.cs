namespace CastingStars.Domain.Security;

/// <summary>Password hashing and verification.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
