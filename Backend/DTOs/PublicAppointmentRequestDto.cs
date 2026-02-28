namespace Backend.DTOs;

/// <summary>
/// DTO per uno slot temporale proposto dal cliente
/// </summary>
public record TimeSlotDto
{
    public string Date { get; init; } = string.Empty;
    public string StartTime { get; init; } = string.Empty;
    public string EndTime { get; init; } = string.Empty;
    public int Priority { get; init; }
}

/// <summary>
/// DTO per richiesta appuntamento da parte del cliente (endpoint pubblico)
/// </summary>
public record PublicAppointmentRequestDto
{
    /// <summary>
    /// Nome completo del cliente
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Email del cliente
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Telefono del cliente
    /// </summary>
    public string Phone { get; init; } = string.Empty;

    /// <summary>
    /// Tipo di problema / motivo dell'appuntamento
    /// </summary>
    public string ProblemType { get; init; } = string.Empty;

    /// <summary>
    /// Note aggiuntive (opzionale)
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Slot temporali disponibili proposti dal cliente (ordinati per priorità)
    /// </summary>
    public List<TimeSlotDto> TimeSlots { get; init; } = new();

    // Manteniamo per retrocompatibilità (opzionale)
    [Obsolete("Usa TimeSlots invece")]
    public DateTime? PreferredDateTime { get; init; }
}

/// <summary>
/// Risposta alla richiesta di appuntamento
/// </summary>
public record PublicAppointmentResponseDto
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public int? AppointmentId { get; init; }
    public string? ConfirmationCode { get; init; }
}
