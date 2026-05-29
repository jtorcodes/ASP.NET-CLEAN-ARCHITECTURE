using MediatR;
using Server.Application.Common;

namespace Server.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<Result<Guid>>;