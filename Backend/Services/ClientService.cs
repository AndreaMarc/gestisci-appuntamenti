using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _repository;

    public ClientService(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClientDto>> GetAllAsync()
    {
        var clients = await _repository.GetAllAsync();
        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await _repository.GetByIdAsync(id);
        return client == null ? null : ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(CreateClientDto dto)
    {
        var client = new Client
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Notes = dto.Notes
        };

        var created = await _repository.CreateAsync(client);
        return ToDto(created);
    }

    public async Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto)
    {
        var client = await _repository.GetByIdAsync(id);
        if (client == null) return null;

        if (dto.FullName != null) client.FullName = dto.FullName;
        if (dto.Email != null) client.Email = dto.Email;
        if (dto.Phone != null) client.Phone = dto.Phone;
        if (dto.Notes != null) client.Notes = dto.Notes;

        await _repository.UpdateAsync(client);
        return ToDto(client);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _repository.GetByIdAsync(id);
        if (client == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    private static ClientDto ToDto(Client c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        Email = c.Email,
        Phone = c.Phone,
        Notes = c.Notes,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };
}
