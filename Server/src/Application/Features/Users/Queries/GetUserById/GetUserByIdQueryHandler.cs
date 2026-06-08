using Server.Application.Common;
using Server.Application.Features.Users.Dtos;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;

namespace Server.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken token)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, token);
        if (user is null)
        {
            return Result<UserDto>.Failure($"User with id '{request.Id}' was not found.", ResultErrorCode.NotFound);
        }

        return Result<UserDto>.Success(UserDto.From(user));
    }
}