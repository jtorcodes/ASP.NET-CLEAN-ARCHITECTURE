using Server.Application.Common;
using Server.Application.Interfaces;

namespace Server.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(
    Guid Id,
    string Email,
    string? Password,
    string? ConfirmPassword
) : IRequest<Result>;
