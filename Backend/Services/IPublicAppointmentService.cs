using Backend.DTOs;

namespace Backend.Services;

public interface IPublicAppointmentService
{
    Task<PublicAppointmentResponseDto> RequestAppointmentAsync(PublicAppointmentRequestDto request);
    Task<List<DateTime>> GetAvailableSlotsAsync(DateTime date, int serviceDurationMinutes = 60);
}
