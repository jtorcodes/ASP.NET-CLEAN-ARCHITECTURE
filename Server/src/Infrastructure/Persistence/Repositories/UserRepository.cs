using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Specifications;
using Server.Domain.Models;

namespace Server.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DataContext _dataContext;

    public UserRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<int> CountAsync(ISpecification<User> specification, CancellationToken cancellationToken)
    {
        return await ApplySpecification(specification)
            .CountAsync(cancellationToken);
    }

    public async Task<PagedResult<User>> GetPagedAsync(ISpecification<User> specification, IPagedRequest request, CancellationToken cancellationToken)
    {
        var skip = request.Skip;
        var take = request.Take;

        var total = await ApplySpecification(specification).CountAsync(cancellationToken);
        var items = await ApplySpecification(specification)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>(items, total, take == 0 ? 1 : (skip / take) + 1, take);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var specification = new UserByIdSpecification(id);
        return await ApplySpecification(specification)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken)
    {
        var specification = new UserByEmailSpecification(email, excludeUserId);
        return await ApplySpecification(specification)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _dataContext.Users.AddAsync(user, cancellationToken);
        await _dataContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _dataContext.Users.Update(user);
        await _dataContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<User> ApplySpecification(ISpecification<User> specification)
    {
        return SpecificationEvaluator.Default.GetQuery(_dataContext.Users.AsQueryable(), specification);
    }
}
