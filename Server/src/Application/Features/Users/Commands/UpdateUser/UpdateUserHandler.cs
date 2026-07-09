using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
using Server.Application.Interfaces.Services;

namespace Server.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UpdateUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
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

        _unitOfWork.Update(user);
        var changes = await _unitOfWork.SaveChangesAsync(token);
        if (changes == 0)
        {
            return Result.Failure("No changes were made.", ResultErrorCode.BadRequest);
        }

        return Result.Success();
    }
}