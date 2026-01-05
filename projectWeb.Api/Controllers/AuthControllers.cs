using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectWeb.Application.DTOs;
using projectWeb.Application.Interfaces;

namespace projectWeb.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthControllers :ControllerBase
{
    private readonly IAuthService _authService;

    public AuthControllers(IAuthService authService)
    {
        _authService = authService;
    }

    
    [HttpPost("register")]
    [Authorize(Roles =  "Admin")]
    public async Task<IActionResult> Register([FromBody] AdminCreateUserDto request)
    {
        Console.Write("entro a register");
        var result = await _authService.AdminRegisterAsync(request);
        if (result == null) return  BadRequest("no se pudo registar ");
        return Ok(result);
    }
    
    [HttpPost("register/user")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterUser([FromBody] EmployeeSelfCreateDto request)
    {
        Console.Write("entro a register");
        var result = await _authService.EmployeeSelfRegisterAsync(request);
        if (result == null) return  BadRequest("no se pudo registar ");
        return Ok(result);
    }
    

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
            return Unauthorized("Credenciales incorrectas.");
        
        return Ok(result);
    }
    
}