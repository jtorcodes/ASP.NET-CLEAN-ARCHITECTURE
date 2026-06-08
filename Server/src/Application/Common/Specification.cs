using System.Linq.Expressions;
using Server.Application.Interfaces;

namespace Server.Application.Common;

public abstract class Specification<T> : ISpecification<T>
{
    private readonly List<Expression<Func<T, bool>>> _criteria = new();
    private readonly List<OrderBy<T>> _orderByExpressions = new();

    public IReadOnlyList<Expression<Func<T, bool>>> Criteria => _criteria;
    public IReadOnlyList<OrderBy<T>> OrderByExpressions => _orderByExpressions;

    protected void Where(Expression<Func<T, bool>> expression)
    {
        _criteria.Add(expression);
    }

    protected void OrderBy(Expression<Func<T, object?>> expression)
    {
        _orderByExpressions.Add(new OrderBy<T>(expression, Ascending: true));
    }

    protected void OrderByDescending(Expression<Func<T, object?>> expression)
    {
        _orderByExpressions.Add(new OrderBy<T>(expression, Ascending: false));
    }
}

public static class SpecificationEvaluator
{
    public static IQueryable<T> GetQuery<T>(IQueryable<T> query, ISpecification<T> specification)
    {
        if (specification is null)
        {
            return query;
        }

        foreach (var criterion in specification.Criteria)
        {
            query = query.Where(criterion);
        }

        if (!specification.OrderByExpressions.Any())
        {
            return query;
        }

        IOrderedQueryable<T>? orderedQuery = null;
        for (var i = 0; i < specification.OrderByExpressions.Count; i++)
        {
            var orderBy = specification.OrderByExpressions[i];
            if (i == 0)
            {
                orderedQuery = orderBy.Ascending
                    ? query.OrderBy(orderBy.KeySelector)
                    : query.OrderByDescending(orderBy.KeySelector);
            }
            else
            {
                orderedQuery = orderBy.Ascending
                    ? orderedQuery!.ThenBy(orderBy.KeySelector)
                    : orderedQuery!.ThenByDescending(orderBy.KeySelector);
            }
        }

        return orderedQuery ?? query;
    }
}
