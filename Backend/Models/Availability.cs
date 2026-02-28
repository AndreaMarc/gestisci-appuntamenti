namespace Backend.Models;

/// <summary>
/// Disponibilità orari settimanali del professionista
/// </summary>
public class Availability
{
    public int Id { get; set; }
    public int DayOfWeek { get; set; } // 0=Domenica, 1=Lunedì, ..., 6=Sabato
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsActive { get; set; } = true;

    // Audit fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
