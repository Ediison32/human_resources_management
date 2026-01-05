namespace projectWeb.Application.DTOs;

public class AdminCreateUserDto
{
    // Authentication
    public string Email { get; set; }
    public string Password { get; set; }   // Se convertirá a PasswordHash
    public string Role { get; set; }       // Admin | Employee

    // Personal Data
    public string Document { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }

    // Job Data
    public string Position { get; set; }
    public decimal? Salary { get; set; }
    public DateTime? HireDate { get; set; }
    public string Status { get; set; }

    // Education
    public string EducationLevel { get; set; }
    public string ProfessionalProfile { get; set; }

    // Department
    public string Department { get; set; }
}