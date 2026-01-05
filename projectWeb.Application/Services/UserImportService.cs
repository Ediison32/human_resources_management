using projectWeb.Domain.Entities;
using projectWeb.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using projectWeb.Infrastructure;


namespace projectWeb.Application.Services;

public class UserImportService
{
    private readonly IRepository<User> _userRepository;

    public UserImportService(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<string>> ImportUsersFromExcelAsync(IFormFile file)
    {
        // 1. Leer Excel
        var rows = ExcelReader.ReadUsers(file); // retorna lista de DTOs o User

        var errors = new List<string>();

        foreach (var row in rows)
        {
            try
            {
                // 2. Validar datos obligatorios
                if (string.IsNullOrEmpty(row.Email) || string.IsNullOrEmpty(row.FirstName))
                {
                    errors.Add($"Fila {row.Document}: Email o Nombre faltante");
                    continue;
                }

                // 3. Mapear a entidad
                var user = new User
                {
                    Document = row.Document,
                    FirstName = row.FirstName,
                    LastName = row.LastName,
                    Email = row.Email,
                    BirthDate = row.BirthDate,
                    Address = row.Address,
                    Phone = row.Phone,
                    Position = row.Position,
                    Salary = row.Salary,
                    HireDate = row.HireDate,
                    Status = row.Status,
                    EducationLevel = row.EducationLevel,
                    ProfessionalProfile = row.ProfessionalProfile,
                    Department = row.Department,
                    UpdatedAt = DateTime.UtcNow
                };

                // 4. Registrar o actualizar
                await _userRepository.UpsertAsync(user);
            }
            catch (Exception ex)
            {
                errors.Add($"Fila {row.Document}: {ex.Message}");
            }
        }

        return errors;
    }
}