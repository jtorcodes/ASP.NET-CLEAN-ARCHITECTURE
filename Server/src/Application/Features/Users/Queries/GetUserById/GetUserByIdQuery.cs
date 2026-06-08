using Server.Application.Common;
using Server.Application.Features.Users.Dtos;
using Server.Application.Interfaces;

namespace Server.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<Result<UserDto>>;
