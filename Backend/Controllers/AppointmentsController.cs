using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Recupera tutti gli appuntamenti con filtri opzionali
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? status)
    {
        var appointments = await _service.GetAllAsync(startDate, endDate, status);
        return Ok(appointments);
    }

    /// <summary>
    /// Recupera un appuntamento per ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetById(int id)
    {
        var appointment = await _service.GetByIdAsync(id);
        if (appointment == null)
            return NotFound(new { message = "Appuntamento non trovato" });

        return Ok(appointment);
    }

    /// <summary>
    /// Crea un nuovo appuntamento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto dto)
    {
        var appointment = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    /// <summary>
    /// Aggiorna un appuntamento esistente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<AppointmentDto>> Update(int id, [FromBody] UpdateAppointmentDto dto)
    {
        var appointment = await _service.UpdateAsync(id, dto);
        if (appointment == null)
            return NotFound(new { message = "Appuntamento non trovato" });

        return Ok(appointment);
    }

    /// <summary>
    /// Elimina un appuntamento (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Appuntamento non trovato" });

        return NoContent();
    }
}
