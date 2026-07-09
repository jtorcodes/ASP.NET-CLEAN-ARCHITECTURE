using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Interfaces.Services;
using Server.Domain.Models;

namespace Server.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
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

        _unitOfWork.Add(user);
        var changes = await _unitOfWork.SaveChangesAsync(token);
        if (changes == 0)
        {
            return Result<Guid>.Failure("No changes were made.", ResultErrorCode.BadRequest);
        }

        return Result<Guid>.Success(user.Id);
    }
}