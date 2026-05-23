using AppCore.DTOs;
using AppCore.Exceptions;
using AppCore.Models;
using AppCore.Repositories;

namespace AppCore.Services;

public class ParkingGateService(IParkingUnitOfWork unit) : IParkingGateService
{
    public async Task<ParkingGateDto?> GetById(Guid id)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        return entity is null ? null : (ParkingGateDto)entity;
    }

    public async Task<ParkingGateDto?> GetByName(string name)
    {
        var entity = await unit.Gates.FindByNameAsync(name);
        return entity is null ? null : (ParkingGateDto)entity;
    }

    public async Task<PagedResult<ParkingGateDto>> GetAll(int page, int pageSize)
    {
        var paged = await unit.Gates.FindPagedAsync(page, pageSize);
        var items = paged.Items.Select(e => (ParkingGateDto)e).ToList();
        return new PagedResult<ParkingGateDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }

    public async Task<ParkingGateDto> Add(CreateGateDto gateDto, string? currentUserId = null)
    {
        var entity = new ParkingGate
        {
            Name = gateDto.Name,
            Type = gateDto.Type,
            Location = gateDto.Location,
            IsOperational = gateDto.IsOperational,
            CreatedByUserId = currentUserId
        };
        var added = await unit.Gates.AddAsync(entity);
        await unit.SaveChangesAsync();
        return added;
    }

    public async Task<ParkingGateDto?> Update(Guid id, UpdateGateDto gateDto, string? currentUserId = null, bool isAdmin = false)
    {
        var entity = await unit.Gates.FindByIdAsync(id);
        if (entity is null) return null;

        EnsureOwnerOrAdmin(entity.CreatedByUserId, currentUserId, isAdmin, "edit gate");

        entity.Name = gateDto.Name;
        entity.Type = gateDto.Type;
        var updated = await unit.Gates.UpdateAsync(entity);
        await unit.SaveChangesAsync();
        return updated;
    }

    public async Task<ParkingGateDto> UpdateOperationalStatus(Guid id, bool isOperational, string? currentUserId = null, bool isAdmin = false)
    {
        var entity = await unit.Gates.FindByIdAsync(id)
            ?? throw new GateNotFoundException($"Gate with id {id} not found.");

        EnsureOwnerOrAdmin(entity.CreatedByUserId, currentUserId, isAdmin, "change gate status");

        entity.IsOperational = isOperational;
        var updated = await unit.Gates.UpdateAsync(entity);
        await unit.SaveChangesAsync();
        return updated;
    }

    public async Task<CameraCaptureDto> AddCapture(Guid gateId, CreateCameraCaptureDto dto, string? currentUserId = null)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId)
            ?? throw new GateNotFoundException($"Gate with id {gateId} not found.");

        var capture = new CameraCapture
        {
            GateName = gate.Name,
            LicensePlate = dto.LicensePlate,
            DetectedBrand = dto.Brand,
            DetectedColor = dto.Color,
            Type = dto.Type,
            ImagePath = dto.ImagePath,
            CapturedAt = DateTime.UtcNow,
            ParkingGateId = gate.Id,
            CreatedByUserId = currentUserId
        };

        var added = await unit.CameraCaptures.AddAsync(capture);
        await unit.SaveChangesAsync();
        return added;
    }

    public async Task<IEnumerable<CameraCaptureDto>> GetCaptures(Guid gateId)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId)
            ?? throw new GateNotFoundException($"Gate with id {gateId} not found.");

        var captures = await unit.CameraCaptures.FindByGateNameAsync(gate.Name);
        return captures.Select(c => (CameraCaptureDto)c);
    }

    public async Task DeleteCapture(Guid gateId, Guid captureId, string? currentUserId = null, bool isAdmin = false)
    {
        var gate = await unit.Gates.FindByIdAsync(gateId)
            ?? throw new GateNotFoundException($"Gate with id {gateId} not found.");

        var capture = await unit.CameraCaptures.FindByIdAsync(captureId);
        if (capture is null || (capture.ParkingGateId.HasValue && capture.ParkingGateId != gate.Id))
        {
            throw new KeyNotFoundException($"Capture with id {captureId} not found for gate {gateId}.");
        }

        EnsureOwnerOrAdmin(capture.CreatedByUserId, currentUserId, isAdmin, "delete capture");

        await unit.CameraCaptures.RemoveByIdAsync(captureId);
        await unit.SaveChangesAsync();
    }

    private static void EnsureOwnerOrAdmin(string? ownerId, string? currentUserId, bool isAdmin, string operation)
    {
        if (isAdmin) return;
        if (ownerId is null) return; // brak właściciela (np. seed) — dostęp dla zalogowanych
        if (string.Equals(ownerId, currentUserId, StringComparison.OrdinalIgnoreCase)) return;
        throw new ForbiddenOperationException(
            $"User {currentUserId ?? "<anonymous>"} cannot {operation} owned by {ownerId}.");
    }
}
