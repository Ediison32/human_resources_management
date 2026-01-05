using AutoMapper;
using projectWeb.Domain.Entities;

namespace projectWeb.Application.DTOs;

public class MapProfile :  Profile
{
    public MapProfile()
    {
        // ---- Registro ----
        CreateMap<AdminCreateUserDto, User>();
        CreateMap<EmployeeSelfCreateDto, User>();

        // ---- Update ----
        CreateMap<EmployeeSelfCreateDto, User>();

        // ---- Respuestas ----
        CreateMap<User, UserResponseDto>();

        // ---- Auth ----
        CreateMap<User, AuthResponseDto>();
        CreateMap<AuthResponseDto, User>();

        // Login y Refresh NO mapean hacia User porque solo contienen datos simples
        // pero los dejamos por si algún proceso quiere mapearlos a algún otro DTO en el futuro
        CreateMap<LoginDto, User>();
        CreateMap<RefreshTokenDto, User>();
        
    }
}