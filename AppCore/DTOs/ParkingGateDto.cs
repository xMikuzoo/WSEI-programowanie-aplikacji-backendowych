using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record ParkingGateDto(
    string Name,
    GateType Type,
    string Location,
    bool IsOperational
);
