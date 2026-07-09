using FluentValidation;

namespace Server.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress();

        When(command => !string.IsNullOrWhiteSpace(command.Password), () =>
        {
            RuleFor(command => command.Password)
                .MinimumLength(6);

            RuleFor(command => command.ConfirmPassword)
                .Equal(command => command.Password)
                .WithMessage("Password and confirm password do not match.");
        });
    }
}