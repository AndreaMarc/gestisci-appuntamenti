using Backend.Configuration;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class PublicAppointmentService : IPublicAppointmentService
{
    private readonly ApplicationDbContext _context;

    public PublicAppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PublicAppointmentResponseDto> RequestAppointmentAsync(PublicAppointmentRequestDto request)
    {
        try
        {
            // 1. Verifica se il cliente esiste già, altrimenti crealo
            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == request.Email && !c.IsDeleted);

            if (client == null)
            {
                client = new Client
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Phone = request.Phone,
                    Notes = "Cliente creato da richiesta appuntamento online",
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Clients.Add(client);
                await _context.SaveChangesAsync();
            }

            // 2. Prendi il primo servizio disponibile (o uno di default)
            var defaultService = await _context.Services
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.Id)
                .FirstOrDefaultAsync();

            if (defaultService == null)
            {
                return new PublicAppointmentResponseDto
                {
                    Success = false,
                    Message = "Nessun servizio disponibile al momento. Contattaci direttamente."
                };
            }

            // 3. Usa il primo slot temporale proposto o fallback al vecchio metodo
            DateTime startDateTime;
            DateTime endDateTime;

            if (request.TimeSlots != null && request.TimeSlots.Any())
            {
                var firstSlot = request.TimeSlots.OrderBy(ts => ts.Priority).First();
                var slotDate = DateTime.Parse(firstSlot.Date);
                var startTime = TimeSpan.Parse(firstSlot.StartTime);
                var endTime = TimeSpan.Parse(firstSlot.EndTime);

                startDateTime = slotDate.Date.Add(startTime);
                endDateTime = slotDate.Date.Add(endTime);
            }
            else if (request.PreferredDateTime.HasValue)
            {
                // Retrocompatibilità
                startDateTime = request.PreferredDateTime.Value;
                endDateTime = startDateTime.AddMinutes(defaultService.DurationMinutes);
            }
            else
            {
                return new PublicAppointmentResponseDto
                {
                    Success = false,
                    Message = "Nessuno slot temporale fornito."
                };
            }

            // 4. Crea l'appuntamento
            var appointment = new Appointment
            {
                Title = $"Richiesta: {request.ProblemType}",
                StartDateTime = startDateTime,
                EndDateTime = endDateTime,
                Notes = request.Notes,
                ProblemType = request.ProblemType,
                Status = "Pending", // Sempre in attesa, l'admin sceglierà lo slot
                ClientId = client.Id,
                ServiceId = defaultService.Id,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // 5. Aggiungi tutti gli slot temporali proposti
            if (request.TimeSlots != null && request.TimeSlots.Any())
            {
                foreach (var slotDto in request.TimeSlots)
                {
                    var slotDate = DateTime.Parse(slotDto.Date);
                    var startTime = TimeSpan.Parse(slotDto.StartTime);
                    var endTime = TimeSpan.Parse(slotDto.EndTime);

                    var timeSlot = new AppointmentTimeSlot
                    {
                        AppointmentId = appointment.Id,
                        ProposedDate = slotDate,
                        StartTime = startTime,
                        EndTime = endTime,
                        Priority = slotDto.Priority,
                        IsSelected = slotDto.Priority == 0, // Il primo è pre-selezionato
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.AppointmentTimeSlots.Add(timeSlot);
                }

                await _context.SaveChangesAsync();
            }

            // 6. Genera codice conferma semplice
            var confirmationCode = $"APP-{appointment.Id:D6}";
            var message = request.TimeSlots != null && request.TimeSlots.Any()
                ? "Richiesta ricevuta! Ti contatteremo a breve per confermare l'appuntamento nella fascia oraria più comoda per entrambi."
                : "Richiesta ricevuta! Ti contatteremo a breve per confermare l'appuntamento.";

            return new PublicAppointmentResponseDto
            {
                Success = true,
                Message = message,
                AppointmentId = appointment.Id,
                ConfirmationCode = confirmationCode
            };
        }
        catch (Exception ex)
        {
            return new PublicAppointmentResponseDto
            {
                Success = false,
                Message = $"Errore durante la creazione della richiesta: {ex.Message}"
            };
        }
    }

    public async Task<List<DateTime>> GetAvailableSlotsAsync(DateTime date, int serviceDurationMinutes = 60)
    {
        var availableSlots = new List<DateTime>();

        // Recupera disponibilità per il giorno della settimana
        int dayOfWeek = (int)date.DayOfWeek;
        var availabilities = await _context.Availabilities
            .Where(a => a.DayOfWeek == dayOfWeek && a.IsActive)
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        if (!availabilities.Any())
            return availableSlots;

        // Recupera appuntamenti già prenotati per quel giorno
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1);
        var bookedAppointments = await _context.Appointments
            .Where(a => !a.IsDeleted)
            .Where(a => a.Status != "Cancelled")
            .Where(a => a.StartDateTime >= startOfDay && a.StartDateTime < endOfDay)
            .ToListAsync();

        // Per ogni blocco di disponibilità, genera slot ogni 30 minuti
        foreach (var availability in availabilities)
        {
            var slotStart = date.Date.Add(availability.StartTime);
            var slotEnd = date.Date.Add(availability.EndTime);

            while (slotStart.AddMinutes(serviceDurationMinutes) <= slotEnd)
            {
                // Verifica se lo slot è libero
                var slotEndTime = slotStart.AddMinutes(serviceDurationMinutes);
                bool isBooked = bookedAppointments.Any(a =>
                    (a.StartDateTime < slotEndTime && a.EndDateTime > slotStart));

                if (!isBooked && slotStart > DateTime.Now)
                {
                    availableSlots.Add(slotStart);
                }

                slotStart = slotStart.AddMinutes(30); // Slot ogni 30 minuti
            }
        }

        return availableSlots;
    }
}
