using AppCore.DTOs;
using AppCore.Models;
using AppCore.Models.Enums;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class MemoryParkingGateService(IParkingUnitOfWork unit) : IParkingGateService
{
    public async Task<ParkingGateDto?> GetById(Guid id)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }
        return entity;
    }

    public async Task<ParkingGateDto?> GetByName(string name)
    {
        var entity = await unit.Gates.FindByNameAsync(name);
        if (entity is null)
        {
            return null;
        }
        return entity;
    }

    public async Task<IEnumerable<ParkingGateDto>> GetAll(int page, int pageSize)
    {
        var entities = await unit.Gates.FindPagedAsync(page, pageSize);
        return entities.Select(e => (ParkingGateDto)e);
    }

    public async Task<ParkingGateDto> Add(CreateGateDto gateDto)
    {
        var entity = new ParkingGate
        {
            Id = Guid.NewGuid(),
            Name = gateDto.Name,
            IsOperational = gateDto.IsOperational,
            Location = gateDto.Location,
            Type = gateDto.Type
        };
        var added = await unit.Gates.AddAsync(entity);
        return added;
    }

    public async Task<ParkingGateDto?> Update(Guid id, UpdateGateDto gateDto)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            return null;
        }
        entity.Name = gateDto.Name;
        entity.Type = gateDto.Type;
        var updated = await unit.Gates.UpdateAsync(entity);
        return updated;
    }

    public async Task<ParkingGateDto> UpdateOperationalStatus(Guid id, bool isOperational)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException($"Gate with id {id} not found.");
        }
        entity.IsOperational = isOperational;
        var updated = await unit.Gates.UpdateAsync(entity);
        return updated;
    }
}