namespace Backend.DTOs;

/// <summary>
/// DTO per visualizzazione servizio
/// </summary>
public record ServiceDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int DurationMinutes { get; init; }
    public string? Color { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO per creazione servizio
/// </summary>
public record CreateServiceDto
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int DurationMinutes { get; init; } = 60;
    public string? Color { get; init; }
}

/// <summary>
/// DTO per aggiornamento servizio
/// </summary>
public record UpdateServiceDto
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public decimal? Price { get; init; }
    public int? DurationMinutes { get; init; }
    public string? Color { get; init; }
}
