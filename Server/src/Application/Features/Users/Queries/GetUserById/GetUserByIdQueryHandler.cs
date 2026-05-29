using AutoMapper;
using MediatR;
using Server.Application.Common;
using Server.Application.Features.Users.Dtos;
using Server.Application.Interfaces;

namespace Server.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
        {
            return Result<UserDto>.Failure($"User with id '{request.Id}' was not found.", ResultErrorCode.NotFound);
        }

        return Result<UserDto>.Success(_mapper.Map<UserDto>(user));
    }
}