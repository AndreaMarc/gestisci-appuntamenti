namespace Backend.DTOs;

/// <summary>
/// DTO per visualizzazione cliente
/// </summary>
public record ClientDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Notes { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO per creazione cliente
/// </summary>
public record CreateClientDto
{
    public string FullName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Notes { get; init; }
}

/// <summary>
/// DTO per aggiornamento cliente
/// </summary>
public record UpdateClientDto
{
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Notes { get; init; }
}
