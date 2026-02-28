using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _repository;

    public ServiceService(IServiceRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ServiceDto>> GetAllAsync()
    {
        var services = await _repository.GetAllAsync();
        return services.Select(ToDto).ToList();
    }

    public async Task<ServiceDto?> GetByIdAsync(int id)
    {
        var service = await _repository.GetByIdAsync(id);
        return service == null ? null : ToDto(service);
    }

    public async Task<ServiceDto> CreateAsync(CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            Color = dto.Color
        };

        var created = await _repository.CreateAsync(service);
        return ToDto(created);
    }

    public async Task<ServiceDto?> UpdateAsync(int id, UpdateServiceDto dto)
    {
        var service = await _repository.GetByIdAsync(id);
        if (service == null) return null;

        if (dto.Name != null) service.Name = dto.Name;
        if (dto.Description != null) service.Description = dto.Description;
        if (dto.Price.HasValue) service.Price = dto.Price.Value;
        if (dto.DurationMinutes.HasValue) service.DurationMinutes = dto.DurationMinutes.Value;
        if (dto.Color != null) service.Color = dto.Color;

        await _repository.UpdateAsync(service);
        return ToDto(service);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _repository.GetByIdAsync(id);
        if (service == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    private static ServiceDto ToDto(Service s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Description = s.Description,
        Price = s.Price,
        DurationMinutes = s.DurationMinutes,
        Color = s.Color,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };
}
