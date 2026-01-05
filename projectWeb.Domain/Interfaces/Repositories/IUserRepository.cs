namespace projectWeb.Domain.Interfaces.Repositories;

public interface IUserRepository <T>
{
    Task UpsertAsync(T user); 
}