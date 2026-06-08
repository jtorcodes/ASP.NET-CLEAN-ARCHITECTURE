using Server.Application.Common;
using Server.Domain.Models;

namespace Server.Application.Interfaces.Repository;

public interface IUserRepository
{
    Task<int> CountAsync(ISpecification<User> specification, CancellationToken token);
    Task<PagedResult<User>> GetPagedAsync(ISpecification<User> specification, IPagedRequest request, CancellationToken token);
    Task<User?> GetByIdAsync(Guid id, CancellationToken token);
    Task<User?> GetByEmailAsync(string email, Guid? excludeUserId, CancellationToken token);
    Task AddAsync(User user, CancellationToken token);
    Task UpdateAsync(User user, CancellationToken token);
}
