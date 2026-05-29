using Ardalis.Specification;
using Server.Domain.Models;

namespace Server.Application.Specifications;

public class UserByEmailSpecification : Specification<User>
{
    public UserByEmailSpecification(string email, Guid? excludeUserId = null)
    {
        Query.Where(user => user.Email == email);

        if (excludeUserId is not null)
        {
            Query.Where(user => user.Id != excludeUserId.Value);
        }
    }
}
