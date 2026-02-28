using Backend.Models;

namespace Backend.Repositories;

public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, string? status = null);
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task DeleteAsync(int id);
    Task<int> CountAsync();
}
