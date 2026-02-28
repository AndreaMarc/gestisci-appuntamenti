namespace Backend.DTOs;

/// <summary>
/// DTO per visualizzazione appuntamento
/// </summary>
public record AppointmentDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime StartDateTime { get; init; }
    public DateTime EndDateTime { get; init; }
    public string? Notes { get; init; }
    public string Status { get; init; } = string.Empty;

    // Dati client
    public int ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string? ClientEmail { get; init; }
    public string? ClientPhone { get; init; }

    // Dati servizio
    public int ServiceId { get; init; }
    public string ServiceName { get; init; } = string.Empty;
    public decimal ServicePrice { get; init; }
    public int ServiceDurationMinutes { get; init; }
    public string? ServiceColor { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO per creazione appuntamento
/// </summary>
public record CreateAppointmentDto
{
    public string Title { get; init; } = string.Empty;
    public DateTime StartDateTime { get; init; }
    public int ClientId { get; init; }
    public int ServiceId { get; init; }
    public string? Notes { get; init; }
}

/// <summary>
/// DTO per aggiornamento appuntamento
/// </summary>
public record UpdateAppointmentDto
{
    public string? Title { get; init; }
    public DateTime? StartDateTime { get; init; }
    public int? ClientId { get; init; }
    public int? ServiceId { get; init; }
    public string? Notes { get; init; }
    public string? Status { get; init; }
}

/// <summary>
/// DTO per lista appuntamenti con paginazione
/// </summary>
public record AppointmentListDto
{
    public List<AppointmentDto> Items { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}
