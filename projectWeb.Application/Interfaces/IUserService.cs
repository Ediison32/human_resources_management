using projectWeb.Application.DTOs.newusersdtos;
using projectWeb.Domain.Entities;

namespace projectWeb.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(UserCreateDto dto);
    Task<UserDto> UpdateUserAsync(int id, UserUpdateDto dto);
    Task<bool> DeleteUserAsync(int id);
}