using Microsoft.EntityFrameworkCore;
using projectWeb.Domain.Entities;
using projectWeb.Domain.Interfaces.Repositories;
using projectWeb.Infrastructure.Data;

namespace projectWeb.Infrastructure.Repositories;

public class GenealRepository : IRepository<User>
{
    private readonly AppDbContext _context;
    public GenealRepository(AppDbContext context)
    {
        _context = context; 
    }
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> CreateAsync(User entity)
    {
        _context.Users.Add(entity);
        
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<User> UpdateAsync(User entity)
    {
        _context.Users.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(User entity)
    {
        _context.Users.Remove(entity);  
        await _context.SaveChangesAsync();
        return true;
    }

    public Task UpsertAsync(User user)
    {
        throw new NotImplementedException();
    }
}