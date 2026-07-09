using FluentValidation;

namespace Server.Application.Features.Auth.Commands.RefreshSession;

public class RefreshSessionCommandValidator : AbstractValidator<RefreshSessionCommand>
{
    public RefreshSessionCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}