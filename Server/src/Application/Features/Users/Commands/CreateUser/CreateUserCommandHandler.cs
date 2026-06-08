using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Domain.Models;

namespace Server.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken token)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, null, token);
        if (existingUser is not null)
        {
            return Result<Guid>.Failure("A user with this email already exists.", ResultErrorCode.Conflict);
        }

        var (passwordHash, passwordSalt) = _passwordHasher.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt
        };

        await _userRepository.AddAsync(user, token);

        return Result<Guid>.Success(user.Id);
    }
}