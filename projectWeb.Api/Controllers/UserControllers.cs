using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectWeb.Application.DTOs.newusersdtos;
using projectWeb.Application.Interfaces;
using projectWeb.Application.Services;

namespace projectWeb.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserControllers : ControllerBase
{
    private readonly IUserService _userService;
    private readonly UserImportService _userImportService;

    public UserControllers(IUserService userService, UserImportService userImportService)
    {
        _userService = userService;
        _userImportService = userImportService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        return Ok(user);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
    {
        var createdUser = await _userService.CreateUserAsync(dto);
        return Ok(createdUser);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
    {
        var updatedUser = await _userService.UpdateUserAsync(id, dto);
        return Ok(updatedUser);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        return Ok(result);
    }
     
    
    [HttpPost("import")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Archivo no enviado");

        var result = await _userImportService.ImportUsersFromExcelAsync(file);
        return Ok(result);
    }
}