using Server.Application.Common;
using Server.Domain.Models;

namespace Server.Application.Specifications;

public class UserByEmailSpecification : Specification<User>
{
    public UserByEmailSpecification(string email, Guid? excludeUserId = null)
    {
        Where(user => user.Email == email);

        if (excludeUserId is not null)
        {
            Where(user => user.Id != excludeUserId.Value);
        }
    }
}
