namespace projectWeb.Application.DTOs;

public class EmployeeSelfCreateDto
{
    // Personal Data
    public string Document { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; } 
    public string Password{ get; set; } 
    // Education
    public string EducationLevel { get; set; }
    public string ProfessionalProfile { get; set; }
}