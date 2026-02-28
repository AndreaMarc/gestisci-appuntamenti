namespace Backend.Models;

/// <summary>
/// Slot temporale proposto dal cliente per un appuntamento
/// </summary>
public class AppointmentTimeSlot
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public DateTime ProposedDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public int Priority { get; set; } = 0; // 0 = più alta priorità
    public bool IsSelected { get; set; } = false; // Slot selezionato dall'admin

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
