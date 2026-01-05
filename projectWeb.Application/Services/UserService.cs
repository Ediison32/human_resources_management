using AutoMapper;
using projectWeb.Application.DTOs.newusersdtos;
using projectWeb.Application.Interfaces;
using projectWeb.Domain.Entities;
using projectWeb.Domain.Interfaces.Repositories;

namespace projectWeb.Application.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _repository;
    private readonly IMapper _mapper;

    public UserService(IRepository<User> repository , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null) throw new KeyNotFoundException("Usuario no encontrado");
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateUserAsync(UserCreateDto dto)
    {
        // Mapeamos a User
        var user = _mapper.Map<User>(dto);

        // Hashear la contraseña
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // Guardar en BD
        var createdUser = await _repository.CreateAsync(user);
        return _mapper.Map<UserDto>(createdUser);
    }

    public async Task<UserDto> UpdateUserAsync(int id, UserUpdateDto dto)
    {
        var existingUser = await _repository.GetByIdAsync(id);
        if (existingUser == null) throw new KeyNotFoundException("Usuario no encontrado");

        // Mapear los cambios del DTO
        _mapper.Map(dto, existingUser);

        var updatedUser = await _repository.UpdateAsync(existingUser);
        return _mapper.Map<UserDto>(updatedUser);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null) throw new KeyNotFoundException("Usuario no encontrado");

        return await _repository.DeleteAsync(user);
    }
}