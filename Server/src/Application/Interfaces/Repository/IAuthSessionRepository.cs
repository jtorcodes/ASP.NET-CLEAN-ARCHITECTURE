using Server.Domain.Models;

namespace Server.Application.Interfaces.Repository;

public interface IAuthSessionRepository
{
    Task<AuthSession?> GetByRefreshTokenHashAndDeviceIdAsync(string refreshTokenHash, string deviceId, CancellationToken token);
}