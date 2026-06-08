using Server.Domain.Models;

namespace Server.Application.Features.Users.Dtos;

public sealed record UserDto(string Email, string UserName)
{
    public static UserDto From(User user) => new(user.Email, user.UserName);
}