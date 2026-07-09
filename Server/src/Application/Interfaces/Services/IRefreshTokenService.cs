namespace Server.Application.Interfaces.Services;

public interface IRefreshTokenService
{
    string CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
    DateTimeOffset GetRefreshTokenExpiresAt();
}