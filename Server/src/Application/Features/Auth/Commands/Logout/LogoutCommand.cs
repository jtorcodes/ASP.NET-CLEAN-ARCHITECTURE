using Server.Application.Common;
using Server.Application.Interfaces;

namespace Server.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken, string DeviceId) : IRequest<Result>;