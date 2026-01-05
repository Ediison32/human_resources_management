using AutoMapper;
using projectWeb.Domain.Entities;

namespace projectWeb.Application.DTOs.newusersdtos;

public class UserProfile: Profile 
{
    public UserProfile()
    {
        // User -> UserDto
        CreateMap<User, UserDto>();

        // UserCreateDto -> User
        CreateMap<UserCreateDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Hash se genera aparte
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // UserUpdateDto -> User
        CreateMap<UserUpdateDto, User>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));;
    }
}