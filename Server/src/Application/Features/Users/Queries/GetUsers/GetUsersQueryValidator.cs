using FluentValidation;
using Server.Application.Common;

namespace Server.Application.Features.Users.Queries.GetUsers;

public class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    private static readonly HashSet<string> AllowedSortFields =
        ["userName", "email", "createdAt"];

    public GetUsersQueryValidator()
    {
        RuleFor(q => q.Skip)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Skip must be >= 0.");

        RuleFor(q => q.Take)
            .InclusiveBetween(1, 100)
            .WithMessage("Take must be between 1 and 100.");

        RuleFor(q => q.SortBy)
            .Must(s => s is null || AllowedSortFields.Contains(s))
            .WithMessage($"SortBy must be one of: {string.Join(", ", AllowedSortFields)}.");
    }
}