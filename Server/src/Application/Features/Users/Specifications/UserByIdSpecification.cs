using Server.Application.Common;
using Server.Domain.Models;

namespace Server.Application.Specifications;

public class UserByIdSpecification : Specification<User>
{
    public UserByIdSpecification(Guid id)
    {
        Where(user => user.Id == id);
    }
}
