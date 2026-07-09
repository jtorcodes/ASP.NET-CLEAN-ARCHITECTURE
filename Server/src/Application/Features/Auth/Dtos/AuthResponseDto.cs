using System.Text.Json.Serialization;
using Server.Domain.Models;

namespace Server.Application.Features.Auth.Dtos;

public record AuthResponseDto(
    Guid UserId,
    string Email,
    string UserName,
    string AccessToken,
    DateTimeOffset RefreshTokenExpiresAt,
    [property: JsonIgnore] string RefreshToken)
{
    public static AuthResponseDto From(User user, string accessToken, string refreshToken, DateTimeOffset refreshTokenExpiresAt)
        => new(user.Id, user.Email, user.UserName, accessToken, refreshTokenExpiresAt, refreshToken);
}