using Ardalis.Specification;
using Server.Domain.Models;

namespace Server.Application.Specifications;

public class UserByIdSpecification : Specification<User>
{
    public UserByIdSpecification(Guid id)
    {
        Query.Where(user => user.Id == id);
    }
}
