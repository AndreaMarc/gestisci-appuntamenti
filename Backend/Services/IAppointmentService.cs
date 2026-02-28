using Backend.DTOs;

namespace Backend.Services;

public interface IAppointmentService
{
    Task<List<AppointmentDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, string? status = null);
    Task<AppointmentDto?> GetByIdAsync(int id);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto);
    Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentDto dto);
    Task<bool> DeleteAsync(int id);
}
