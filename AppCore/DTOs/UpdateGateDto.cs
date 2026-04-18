using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record UpdateGateDto(
    string Name,
    GateType Type
);
