using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Interfaces.Services;

namespace Server.Application.Features.Auth.Commands.Logout;

public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IAuthSessionRepository _authSessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRefreshTokenService _refreshTokenService;

    public LogoutHandler(
        IAuthSessionRepository authSessionRepository,
        IUnitOfWork unitOfWork,
        IRefreshTokenService refreshTokenService)
    {
        _authSessionRepository = authSessionRepository;
        _unitOfWork = unitOfWork;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken token)
    {
        var refreshTokenHash = _refreshTokenService.HashRefreshToken(request.RefreshToken);
        var session = await _authSessionRepository.GetByRefreshTokenHashAndDeviceIdAsync(refreshTokenHash, request.DeviceId, token);

        if (session is null)
        {
            return Result.Success();
        }

        if (session.RevokedAt is null)
        {
            session.RevokedAt = DateTimeOffset.UtcNow;
            _unitOfWork.Update(session);
            await _unitOfWork.SaveChangesAsync(token);
        }

        return Result.Success();
    }
}