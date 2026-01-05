using projectWeb.Application.DTOs;

namespace projectWeb.Application.Interfaces;

public interface IAuthService
{
        // LOGIN
        Task<UserResponseDto> LoginAsync(LoginDto loginDto);

        // REGISTRO (Solo Admin crea usuarios completos)
        Task<UserResponseDto> AdminRegisterAsync(AdminCreateUserDto dto);

        // EMPLOYEE SELF-REGISTER (opcional)
        Task<UserResponseDto> EmployeeSelfRegisterAsync(EmployeeSelfCreateDto dto);

        // REFRESH TOKEN
        Task<UserResponseDto> RefreshTokenAsync(RefreshTokenDto dto);

        // REVOKE TOKEN
        Task<bool> RevokeTokenAsync(string refreshToken);

        // INFO DEL USUARIO LOGUEADO
        Task<UserResponseDto> GetProfileAsync(int userId);
    
}