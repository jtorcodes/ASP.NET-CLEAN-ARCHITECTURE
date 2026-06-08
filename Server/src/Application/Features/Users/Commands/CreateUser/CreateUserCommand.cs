using Server.Application.Common;
using Server.Application.Interfaces;

namespace Server.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<Result<Guid>>;