using MediatR;
using Server.Application.Common;
using Server.Application.Features.Users.Dtos;

namespace Server.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<Result<UserDto>>;
