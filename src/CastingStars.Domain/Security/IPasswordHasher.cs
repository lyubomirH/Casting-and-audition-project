namespace CastingStars.Domain.Security;

/// <summary>Хеширане и проверка на пароли.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
