namespace Server.Application.Interfaces;

public interface IPasswordHasher
{
    (byte[] PasswordHash, byte[] PasswordSalt) HashPassword(string password);
}
