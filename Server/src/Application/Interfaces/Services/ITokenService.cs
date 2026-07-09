using Server.Domain.Models;

namespace Server.Application.Interfaces.Services;

public interface ITokenService
{
    string CreateToken(User user);
}