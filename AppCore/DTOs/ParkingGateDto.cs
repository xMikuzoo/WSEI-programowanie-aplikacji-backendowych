using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record ParkingGateDto(
    Guid Id,
    string Name,
    GateType Type,
    string Location,
    bool IsOperational
);
