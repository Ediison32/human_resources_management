using Microsoft.EntityFrameworkCore;
using projectWeb.Domain.Entities;

namespace projectWeb.Infrastructure.Data;

public class AppDbContext : DbContext 
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    

  public DbSet<User> Users { get; set; }
  
  
}