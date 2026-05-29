using Ardalis.Specification;
using Server.Application.Common;
using Server.Domain.Models;

namespace Server.Application.Interfaces;

public interface IUserRepository
{
    Task<int> CountAsync(ISpecification<User> specification, CancellationToken cancellationToken);
    Task<PagedResult<User>> GetPagedAsync(ISpecification<User> specification, IPagedRequest request, CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken);
    Task AddAsync(User user, CancellationToken cancellationToken);
    Task UpdateAsync(User user, CancellationToken cancellationToken);
}
