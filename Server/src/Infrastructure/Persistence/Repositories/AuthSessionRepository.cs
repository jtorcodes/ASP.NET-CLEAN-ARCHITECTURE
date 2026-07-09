using Microsoft.EntityFrameworkCore;
using Server.Application.Interfaces.Repository;
using Server.Domain.Models;

namespace Server.Infrastructure.Persistence.Repositories;

public class AuthSessionRepository : IAuthSessionRepository
{
    private readonly DataContext _dataContext;

    public AuthSessionRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<AuthSession?> GetByRefreshTokenHashAndDeviceIdAsync(string refreshTokenHash, string deviceId, CancellationToken token)
    {
        return await _dataContext.AuthSessions
            .FirstOrDefaultAsync(session => session.RefreshTokenHash == refreshTokenHash && session.DeviceId == deviceId, token);
    }
}