using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record CreateGateDto(
    string Name,
    GateType Type,
    string Location,
    bool IsOperational
);
