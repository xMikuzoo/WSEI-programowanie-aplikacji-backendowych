using AppCore.DTOs;

public interface IParkingGateService
{
    Task<ParkingGateDto?> GetById(Guid id);
    Task<ParkingGateDto?> GetByName(string name);
    Task<IEnumerable<ParkingGateDto>> GetAll(int page, int pageSize);
    Task<ParkingGateDto> Add(CreateGateDto gateDto);
    Task<ParkingGateDto?> Update(Guid id, UpdateGateDto gateDto);
    Task<ParkingGateDto> UpdateOperationalStatus(Guid id, bool isOperational);
    Task<CameraCaptureDto> AddCapture(Guid gateId, CreateCameraCaptureDto dto);
    Task<IEnumerable<CameraCaptureDto>> GetCaptures(Guid gateId);
    Task DeleteCapture(Guid gateId, Guid captureId);
}