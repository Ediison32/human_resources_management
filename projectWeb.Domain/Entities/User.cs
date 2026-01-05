namespace projectWeb.Domain.Entities;

public class User
{
    public int Id { get; set; }

    // Authentication
    public string Email { get; set; } = string.Empty;      // Obligatorio, no puede ser null
    public string? PasswordHash { get; set; }             // Puede ser null si no tiene login
    public string Role { get; set; } = "Employee";        // Default a Employee

    // Personal Data
    public string? Document { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }

    // Job Data
    public string? Position { get; set; }
    public decimal? Salary { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Status { get; set; }

    // Education
    public string? EducationLevel { get; set; }
    public string? ProfessionalProfile { get; set; }

    // Department
    public string? Department { get; set; }

    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Tokens
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpire { get; set; }

}