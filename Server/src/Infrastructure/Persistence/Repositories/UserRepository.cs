using Microsoft.EntityFrameworkCore;
using Server.Application.Common;
using Server.Application.Interfaces;
using Server.Application.Interfaces.Repository;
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

    public async Task<int> CountAsync(ISpecification<User> specification, CancellationToken token)
    {
        return await ApplySpecification(specification)
            .CountAsync(token);
    }

    public async Task<PagedResult<User>> GetPagedAsync(ISpecification<User> specification, IPagedRequest request, CancellationToken token)
    {
        var skip = request.Skip;
        var take = request.Take;

        var total = await ApplySpecification(specification).CountAsync(token);
        var items = await ApplySpecification(specification)
            .Skip(skip)
            .Take(take)
            .ToListAsync(token);

        return new PagedResult<User>(items, total, take == 0 ? 1 : (skip / take) + 1, take);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken token)
    {
        var specification = new UserByIdSpecification(id);
        return await ApplySpecification(specification)
            .FirstOrDefaultAsync(token);
    }

    public async Task<User?> GetByEmailAsync(string email, Guid? excludeUserId, CancellationToken token)
    {
        var specification = new UserByEmailSpecification(email, excludeUserId);
        return await ApplySpecification(specification)
            .FirstOrDefaultAsync(token);
    }

    public async Task AddAsync(User user, CancellationToken token)
    {
        await _dataContext.Users.AddAsync(user, token);
        await _dataContext.SaveChangesAsync(token);
    }

    public async Task UpdateAsync(User user, CancellationToken token)
    {
        _dataContext.Users.Update(user);
        await _dataContext.SaveChangesAsync(token);
    }

    private IQueryable<User> ApplySpecification(ISpecification<User> specification)
    {
        return SpecificationEvaluator.GetQuery(_dataContext.Users.AsQueryable(), specification);
    }
}
