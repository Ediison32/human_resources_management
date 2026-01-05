namespace projectWeb.Application.DTOs.newusersdtos;

// Para mostrar
public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Employee";
    public string? Document { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public decimal? Salary { get; set; }
    public string? Status { get; set; }
}

// Para crear
public class UserCreateDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Se convertirá a PasswordHash
    public string Role { get; set; } = "Employee";
    public string? Document { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public decimal? Salary { get; set; }
    public string? Status { get; set; }
}

// Para actualizar
public class UserUpdateDto
{
    public string? Email { get; set; }
    public string? Role { get; set; }
    public string? Document { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public decimal? Salary { get; set; }
    public string? Status { get; set; }
}
