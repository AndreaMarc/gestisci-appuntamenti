using Backend.Models;

namespace Backend.Repositories;

public interface IServiceRepository
{
    Task<List<Service>> GetAllAsync();
    Task<Service?> GetByIdAsync(int id);
    Task<Service> CreateAsync(Service service);
    Task UpdateAsync(Service service);
    Task DeleteAsync(int id);
}
