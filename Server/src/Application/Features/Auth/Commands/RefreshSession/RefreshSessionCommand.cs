using Server.Application.Common;
using Server.Application.Features.Auth.Dtos;
using Server.Application.Interfaces;

namespace Server.Application.Features.Auth.Commands.RefreshSession;

public record RefreshSessionCommand(string RefreshToken, string DeviceId) : IRequest<Result<AuthResponseDto>>;