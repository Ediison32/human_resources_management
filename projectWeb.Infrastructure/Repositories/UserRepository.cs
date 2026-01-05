using Microsoft.EntityFrameworkCore;
using projectWeb.Domain.Entities;
using projectWeb.Domain.Interfaces.Repositories;
using projectWeb.Infrastructure.Data;

namespace projectWeb.Infrastructure.Repositories;

public class UserRepository : IUserRepository<User>
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task UpsertAsync(User user)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Document == user.Document || u.Email == user.Email);

        if (existingUser != null)
        {
            // Actualizar campos
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.BirthDate = user.BirthDate;
            existingUser.Address = user.Address;
            existingUser.Phone = user.Phone;
            existingUser.Position = user.Position;
            existingUser.Salary = user.Salary;
            existingUser.HireDate = user.HireDate;
            existingUser.Status = user.Status;
            existingUser.EducationLevel = user.EducationLevel;
            existingUser.ProfessionalProfile = user.ProfessionalProfile;
            existingUser.Department = user.Department;
            existingUser.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            user.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(user);
        }

        await _context.SaveChangesAsync();
    }
}
