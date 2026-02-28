using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AppointmentDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, string? status = null)
    {
        var appointments = await _repository.GetAllAsync(startDate, endDate, status);
        return appointments.Select(ToDto).ToList();
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);
        return appointment == null ? null : ToDto(appointment);
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            Title = dto.Title,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.StartDateTime.AddMinutes(60), // Calcolato da servizio dopo
            Notes = dto.Notes,
            Status = "Scheduled",
            ClientId = dto.ClientId,
            ServiceId = dto.ServiceId
        };

        var created = await _repository.CreateAsync(appointment);
        // Ricarica con include
        return ToDto(await _repository.GetByIdAsync(created.Id) ?? created);
    }

    public async Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentDto dto)
    {
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null) return null;

        if (dto.Title != null) appointment.Title = dto.Title;
        if (dto.StartDateTime.HasValue) appointment.StartDateTime = dto.StartDateTime.Value;
        if (dto.ClientId.HasValue) appointment.ClientId = dto.ClientId.Value;
        if (dto.ServiceId.HasValue) appointment.ServiceId = dto.ServiceId.Value;
        if (dto.Notes != null) appointment.Notes = dto.Notes;
        if (dto.Status != null) appointment.Status = dto.Status;

        await _repository.UpdateAsync(appointment);
        return ToDto(await _repository.GetByIdAsync(id) ?? appointment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    private static AppointmentDto ToDto(Appointment a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        StartDateTime = a.StartDateTime,
        EndDateTime = a.EndDateTime,
        Notes = a.Notes,
        Status = a.Status,
        ClientId = a.ClientId,
        ClientName = a.Client?.FullName ?? string.Empty,
        ClientEmail = a.Client?.Email,
        ClientPhone = a.Client?.Phone,
        ServiceId = a.ServiceId,
        ServiceName = a.Service?.Name ?? string.Empty,
        ServicePrice = a.Service?.Price ?? 0,
        ServiceDurationMinutes = a.Service?.DurationMinutes ?? 0,
        ServiceColor = a.Service?.Color,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt
    };
}
