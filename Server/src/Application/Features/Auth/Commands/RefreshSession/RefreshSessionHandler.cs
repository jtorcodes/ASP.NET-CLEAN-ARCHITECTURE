using Server.Application.Common;
using Server.Application.Features.Auth.Dtos;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Interfaces.Services;

namespace Server.Application.Features.Auth.Commands.RefreshSession;

public class RefreshSessionHandler : IRequestHandler<RefreshSessionCommand, Result<AuthResponseDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthSessionRepository _authSessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;

    public RefreshSessionHandler(
        IUserRepository userRepository,
        IAuthSessionRepository authSessionRepository,
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService)
    {
        _userRepository = userRepository;
        _authSessionRepository = authSessionRepository;
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Result<AuthResponseDto>> Handle(RefreshSessionCommand request, CancellationToken token)
    {
        var refreshTokenHash = _refreshTokenService.HashRefreshToken(request.RefreshToken);
        var session = await _authSessionRepository.GetByRefreshTokenHashAndDeviceIdAsync(refreshTokenHash, request.DeviceId, token);

        if (session is null || !session.IsActive)
        {
            return Result<AuthResponseDto>.Failure("Session is invalid or expired.", ResultErrorCode.Unauthorized);
        }

        var user = await _userRepository.GetByIdAsync(session.UserId, token);
        if (user is null)
        {
            return Result<AuthResponseDto>.Failure("Session is invalid or expired.", ResultErrorCode.Unauthorized);
        }

        var nextRefreshToken = _refreshTokenService.CreateRefreshToken();
        session.RefreshTokenHash = _refreshTokenService.HashRefreshToken(nextRefreshToken);
        session.ExpiresAt = _refreshTokenService.GetRefreshTokenExpiresAt();
        session.LastUsedAt = DateTimeOffset.UtcNow;

        _unitOfWork.Update(session);

        var changes = await _unitOfWork.SaveChangesAsync(token);
        if (changes == 0)
        {
            return Result<AuthResponseDto>.Failure("No changes were made.", ResultErrorCode.BadRequest);
        }

        var accessToken = _tokenService.CreateToken(user);
        return Result<AuthResponseDto>.Success(AuthResponseDto.From(user, accessToken, nextRefreshToken, session.ExpiresAt));
    }
}