using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Server.Application.Interfaces.Services;

namespace Server.Infrastructure.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IConfiguration _configuration;

    public RefreshTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string CreateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public string HashRefreshToken(string refreshToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToHexString(bytes);
    }

    public DateTimeOffset GetRefreshTokenExpiresAt()
    {
        var daysText = _configuration["Auth:RefreshTokenExpiryDays"];
        var expiryDays = int.TryParse(daysText, out var parsedDays) ? parsedDays : 7;
        return DateTimeOffset.UtcNow.AddDays(expiryDays);
    }
}