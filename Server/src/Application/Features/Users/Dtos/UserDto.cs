using AutoMapper;
using Server.Domain.Models;

namespace Server.Application.Features.Users.Dtos;

public record UserDto(Guid Id, string Email, string UserName);

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>();
    }
}