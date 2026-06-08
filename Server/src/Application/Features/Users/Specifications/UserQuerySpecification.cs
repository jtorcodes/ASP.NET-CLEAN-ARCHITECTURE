using Server.Application.Common;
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
            Where(u =>
                u.UserName.ToLower().Contains(search) ||
                u.Email.ToLower().Contains(search));
        }

        // Sort
        var ascending = query.SortDirection == SortDirection.Asc;

        switch (query.SortBy?.ToLowerInvariant())
        {
            case "email":
                if (ascending) OrderBy(u => u.Email);
                else OrderByDescending(u => u.Email);
                break;
            default:
                if (ascending) OrderBy(u => u.UserName);
                else OrderByDescending(u => u.UserName);
                break;
        }
    }
}