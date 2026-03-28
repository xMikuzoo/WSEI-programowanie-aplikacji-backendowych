using AppCore.DTOs;

public interface IParkingGateService
{
    Task<ParkingGateDto?> GetById(Guid id);
    Task<ParkingGateDto?> GetByName(string name);
    Task<IEnumerable<ParkingGateDto>> GetAll(int page, int pageSize);
    Task<ParkingGateDto> Add(ParkingGateDto gateDto);
    Task<ParkingGateDto> UpdateOperationalStatus(Guid id, bool isOperational);
    
}