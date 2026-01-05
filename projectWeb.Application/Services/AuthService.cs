using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using projectWeb.Application.DTOs;
using projectWeb.Application.Interfaces;
using projectWeb.Domain.Entities;
using projectWeb.Domain.Interfaces.Repositories;

namespace projectWeb.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _repository;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;

    public AuthService(IRepository<User> repository, IMapper mapper, IConfiguration config)
    {
        _repository = repository;
        _mapper = mapper;
        _config = config;
    }
    private readonly int _jwtMinutes = 20;
    private readonly int _refreshTokenDays = 7; 
    
    
    public async Task<UserResponseDto> LoginAsync(LoginDto loginDto)
    {
        var validation = await _repository.GetAllAsync();
        var user = validation.FirstOrDefault(v => v.Email == loginDto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            throw new SecurityException("Credenciales incorrectas");

        return await GenerateTokensAsync(user);

    }

    public async Task<UserResponseDto> AdminRegisterAsync(AdminCreateUserDto dto)
    {
        var validation = await _repository.GetAllAsync();
        var exist = validation.FirstOrDefault(v => v.Email == dto.Email);

        if (exist != null)
            throw new ArgumentException($"Ya existe un usuario con este correo {dto.Email}"); 

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.CreatedAt = DateTime.Now;
        user.UpdatedAt = DateTime.Now;
        
        await _repository.CreateAsync(user);
        return _mapper.Map<UserResponseDto>(user);
    }

    public async Task<UserResponseDto> EmployeeSelfRegisterAsync(EmployeeSelfCreateDto dto)
    {
        var validation = await _repository.GetAllAsync();
        var exist = validation.FirstOrDefault(v => v.Email == dto.Email);

        if (exist != null)
            throw new ArgumentException($"Ya existe un usuario con este correo {dto.Email}"); 

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.CreatedAt = DateTime.Now;
        user.UpdatedAt = DateTime.Now;
        
        await _repository.CreateAsync(user);
        return _mapper.Map<UserResponseDto>(user);
    }

    public async Task<UserResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        if(dto == null || string.IsNullOrEmpty(dto.Token) || string.IsNullOrEmpty(dto.RefreshToken))
            throw new ArgumentException("Token y refreshToken son requeridos.");
       
        // obtner claims aun cuando el token este expirado  

        var principal = getPrincipalFromExpireToken(dto.Token);
        // all
        var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
       
        if (!int.TryParse(userIdClaim, out var userId))
            throw new SecurityException("Token invalido");
       
        var user = await _repository.GetByIdAsync(userId);
        if (user == null)
            throw new SecurityException("Usuario no encontrado");
       
        // 2) Verificar que el refresh token coincide y no esté expirado
        if (user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpire <= DateTime.UtcNow)
            throw new SecurityException("Refresh token invalido o expirado");
       
        // 3) Generar nuevos tokens y guardar el nuevo refresh token
        return await GenerateTokensAsync(user);

    }
    

    public Task<bool> RevokeTokenAsync(string refreshToken)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponseDto> GetProfileAsync(int userId)
    {
        throw new NotImplementedException();
    }
    
    
    
    
    // generarl tokwn 
    
    // JWT 
    private JwtSecurityToken GenerateToken(User user)
    {
        // 1. Key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        // 2. Algoritmo
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        // 3. Claims
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Email, user.Email)
        };

        // generar el jwt
        
        return new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtMinutes),
            signingCredentials:credentials
        );
    }
        // RefreshToken
        private string GenerateRefresh()
        {
            var array = new byte[32];
            using var rgn = RandomNumberGenerator.Create();
            rgn.GetBytes(array);
            return Convert.ToBase64String(array);
        }
        
    

        private ClaimsPrincipal getPrincipalFromExpireToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
                ValidateLifetime = false
            };

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,  StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityException("El token no es valido");

            return principal;
        }
        
        private async Task<UserResponseDto> GenerateTokensAsync(User user)
        {
            var jwtToken = GenerateToken(user);
            var refresh =  GenerateRefresh();

            user.RefreshToken = refresh;
            user.RefreshTokenExpire = DateTime.UtcNow.AddDays(7);
            await _repository.UpdateAsync(user);

            var response = _mapper.Map<UserResponseDto>(user);

            var handelr = new JwtSecurityTokenHandler();
            response.Token = handelr.WriteToken(jwtToken);
        
            return response;
        }
}