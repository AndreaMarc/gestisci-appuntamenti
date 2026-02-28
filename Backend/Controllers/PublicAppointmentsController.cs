using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

/// <summary>
/// Controller pubblico per richieste appuntamenti (senza autenticazione)
/// </summary>
[ApiController]
[Route("api/public/appointments")]
public class PublicAppointmentsController : ControllerBase
{
    private readonly IPublicAppointmentService _service;

    public PublicAppointmentsController(IPublicAppointmentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Richiesta appuntamento da parte del cliente (endpoint pubblico)
    /// </summary>
    /// <param name="request">Dati richiesta appuntamento</param>
    /// <returns>Conferma richiesta con codice</returns>
    [HttpPost("request")]
    public async Task<ActionResult<PublicAppointmentResponseDto>> RequestAppointment(
        [FromBody] PublicAppointmentRequestDto request)
    {
        // Validazione base
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(new PublicAppointmentResponseDto
            {
                Success = false,
                Message = "Il nome è obbligatorio"
            });

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new PublicAppointmentResponseDto
            {
                Success = false,
                Message = "L'email è obbligatoria"
            });

        if (string.IsNullOrWhiteSpace(request.Phone))
            return BadRequest(new PublicAppointmentResponseDto
            {
                Success = false,
                Message = "Il telefono è obbligatorio"
            });

        if (string.IsNullOrWhiteSpace(request.ProblemType))
            return BadRequest(new PublicAppointmentResponseDto
            {
                Success = false,
                Message = "Il tipo di problema è obbligatorio"
            });

        if (request.PreferredDateTime < DateTime.Now)
            return BadRequest(new PublicAppointmentResponseDto
            {
                Success = false,
                Message = "La data deve essere futura"
            });

        var response = await _service.RequestAppointmentAsync(request);

        if (response.Success)
            return Ok(response);
        else
            return BadRequest(response);
    }

    /// <summary>
    /// Recupera gli slot disponibili per una data specifica
    /// </summary>
    /// <param name="date">Data per cui cercare slot disponibili</param>
    /// <param name="durationMinutes">Durata appuntamento in minuti (default 60)</param>
    /// <returns>Lista di date/ore disponibili</returns>
    [HttpGet("available-slots")]
    public async Task<ActionResult<List<DateTime>>> GetAvailableSlots(
        [FromQuery] DateTime date,
        [FromQuery] int durationMinutes = 60)
    {
        if (date.Date < DateTime.Today)
            return BadRequest(new { message = "La data deve essere futura" });

        var slots = await _service.GetAvailableSlotsAsync(date, durationMinutes);
        return Ok(slots);
    }
}
