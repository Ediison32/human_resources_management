namespace projectWeb.Application.DTOs;

public class EmployeeSelfUpdateDto
{
    // Personal Data
    public string Address { get; set; }
    public string Phone { get; set; }

    // Education
    public string EducationLevel { get; set; }
    public string ProfessionalProfile { get; set; }
}