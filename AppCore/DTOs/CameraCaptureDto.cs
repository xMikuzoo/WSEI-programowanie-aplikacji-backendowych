using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record CameraCaptureDto(
    string LicensePlate,
    string Brand,
    string Color,
    string GateName,
    CaptureType Type,
    string? ImagePath = null
);
