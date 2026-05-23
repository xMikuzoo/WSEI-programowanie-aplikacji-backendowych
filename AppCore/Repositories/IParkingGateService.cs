using AppCore.DTOs;
using AppCore.Models;

namespace AppCore.Repositories;

public interface IParkingGateService
{
    Task<ParkingGateDto?> GetById(Guid id);
    Task<ParkingGateDto?> GetByName(string name);
    Task<PagedResult<ParkingGateDto>> GetAll(int page, int pageSize);
    Task<ParkingGateDto> Add(CreateGateDto gateDto, string? currentUserId = null);
    Task<ParkingGateDto?> Update(Guid id, UpdateGateDto gateDto, string? currentUserId = null, bool isAdmin = false);
    Task<ParkingGateDto> UpdateOperationalStatus(Guid id, bool isOperational, string? currentUserId = null, bool isAdmin = false);
    Task<CameraCaptureDto> AddCapture(Guid gateId, CreateCameraCaptureDto dto, string? currentUserId = null);
    Task<IEnumerable<CameraCaptureDto>> GetCaptures(Guid gateId);
    Task DeleteCapture(Guid gateId, Guid captureId, string? currentUserId = null, bool isAdmin = false);
}
