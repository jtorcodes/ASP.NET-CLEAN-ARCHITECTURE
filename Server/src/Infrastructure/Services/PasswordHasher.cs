using System.Security.Cryptography;
using Server.Application.Interfaces.Services;

namespace Server.Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public (byte[] PasswordHash, byte[] PasswordSalt) HashPassword(string password)
    {
        var salt = new byte[16];
        RandomNumberGenerator.Fill(salt);

        var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, salt, 100000, HashAlgorithmName.SHA256, 32);

        return (hash, salt);
    }

    public bool VerifyPassword(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, passwordSalt, 100000, HashAlgorithmName.SHA256, 32);

        return CryptographicOperations.FixedTimeEquals(hash, passwordHash);
    }
}
