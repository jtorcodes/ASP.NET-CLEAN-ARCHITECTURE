using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;

namespace Server.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UpdateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken token)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, token);
        if (user is null)
        {
            return Result.Failure($"User with id '{request.Id}' was not found.", ResultErrorCode.NotFound);
        }

        var existingUser = await _userRepository.GetByEmailAsync(request.Email, user.Id, token);
        if (existingUser is not null)
        {
            return Result.Failure("A user with this email already exists.", ResultErrorCode.Conflict);
        }

        user.Email = request.Email;
        user.UserName = request.Email;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            var (passwordHash, passwordSalt) = _passwordHasher.HashPassword(request.Password);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
        }

        await _userRepository.UpdateAsync(user, token);

        return Result.Success();
    }
}