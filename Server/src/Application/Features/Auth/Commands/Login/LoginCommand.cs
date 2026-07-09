using Server.Application.Common;
using Server.Application.Interfaces;

namespace Server.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password, string DeviceId, string? DeviceName, string? UserAgent, string? IpAddress) : IRequest<Result<Server.Application.Features.Auth.Dtos.AuthResponseDto>>;