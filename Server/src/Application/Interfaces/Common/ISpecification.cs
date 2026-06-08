using System.Linq.Expressions;

namespace Server.Application.Interfaces;

public interface ISpecification<T>
{
    IReadOnlyList<Expression<Func<T, bool>>> Criteria { get; }
    IReadOnlyList<OrderBy<T>> OrderByExpressions { get; }
}

public sealed record OrderBy<T>(Expression<Func<T, object?>> KeySelector, bool Ascending);
