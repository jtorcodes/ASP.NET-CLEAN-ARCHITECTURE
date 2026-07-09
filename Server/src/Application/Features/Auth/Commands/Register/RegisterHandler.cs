using Server.Application.Common;
using Server.Application.Features.Auth.Dtos;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Interfaces.Services;
using Server.Domain.Models;

namespace Server.Application.Features.Auth.Commands.Register;

public class RegisterHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;

    public RegisterHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken token)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, null, token);
        if (existingUser is not null)
        {
            return Result<AuthResponseDto>.Failure("A user with this email already exists.", ResultErrorCode.Conflict);
        }

        var (passwordHash, passwordSalt) = _passwordHasher.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt
        };

        _unitOfWork.Add(user);
        var refreshToken = _refreshTokenService.CreateRefreshToken();
        var refreshTokenHash = _refreshTokenService.HashRefreshToken(refreshToken);
        var refreshTokenExpiresAt = _refreshTokenService.GetRefreshTokenExpiresAt();

        _unitOfWork.Add(new AuthSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            DeviceId = request.DeviceId,
            DeviceName = request.DeviceName,
            UserAgent = request.UserAgent,
            IpAddress = request.IpAddress,
            RefreshTokenHash = refreshTokenHash,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = refreshTokenExpiresAt
        });

        var changes = await _unitOfWork.SaveChangesAsync(token);
        if (changes == 0)
        {
            return Result<AuthResponseDto>.Failure("No changes were made.", ResultErrorCode.BadRequest);
        }

        var accessToken = _tokenService.CreateToken(user);
        return Result<AuthResponseDto>.Success(AuthResponseDto.From(user, accessToken, refreshToken, refreshTokenExpiresAt));
    }
}