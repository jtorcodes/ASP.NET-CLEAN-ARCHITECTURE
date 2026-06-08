using Server.Application.Common;
using Server.Application.Features.Users.Dtos;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Specifications;
using Server.Domain.Models;

namespace Server.Application.Features.Users.Queries.GetUsers;

public class GetUsersQueryHandler : PagedQueryHandler<User, GetUsersQuery, UserDto>
{
    private readonly IUserRepository _userRepository;

    public GetUsersQueryHandler(IUserRepository userRepository) => _userRepository = userRepository;

    protected override Task<PagedResult<User>> GetPagedAsync(GetUsersQuery request, CancellationToken token)
    {
        var specification = new UserQuerySpecification(request);
        return _userRepository.GetPagedAsync(specification, request, token);
    }

    protected override UserDto Map(User entity) => UserDto.From(entity);
}