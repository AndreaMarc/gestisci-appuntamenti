namespace Backend.Models;

/// <summary>
/// Appuntamento
/// </summary>
public class Appointment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string? Notes { get; set; }
    public string? ProblemType { get; set; } // Tipo di problema del cliente
    public string Status { get; set; } = "Pending"; // Pending, Scheduled, Confirmed, Completed, Cancelled

    // Relazioni
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    // Slot temporali proposti dal cliente
    public List<AppointmentTimeSlot> ProposedTimeSlots { get; set; } = new List<AppointmentTimeSlot>();

    // Audit fields
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
}
