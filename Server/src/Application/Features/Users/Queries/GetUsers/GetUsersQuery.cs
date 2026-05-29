using Server.Application.Common;
using Server.Application.Features.Users.Dtos;

namespace Server.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery() : PagedQuery<UserDto>();