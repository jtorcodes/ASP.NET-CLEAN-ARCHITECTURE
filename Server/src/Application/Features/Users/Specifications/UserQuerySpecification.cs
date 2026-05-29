using Ardalis.Specification;
using Server.Application.Features.Users.Queries.GetUsers;
using Server.Domain.Enums;
using Server.Domain.Models;

namespace Server.Application.Specifications;

public class UserQuerySpecification : Specification<User>
{
    public UserQuerySpecification(GetUsersQuery query)
    {
        // Search
        if (!string.IsNullOrWhiteSpace(query.SearchValue))
        {
            var search = query.SearchValue.Trim().ToLowerInvariant();
            Query.Where(u =>
                u.UserName.ToLower().Contains(search) ||
                u.Email.ToLower().Contains(search));
        }

        // Sort
        var ascending = query.SortDirection == SortDirection.Asc;

        switch (query.SortBy?.ToLowerInvariant())
        {
            case "email":
                if (ascending) Query.OrderBy(u => u.Email);
                else Query.OrderByDescending(u => u.Email);
                break;
            default:
                if (ascending) Query.OrderBy(u => u.UserName);
                else Query.OrderByDescending(u => u.UserName);
                break;
        }
    }
}