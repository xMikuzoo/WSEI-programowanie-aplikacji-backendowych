using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record CameraCaptureDto(
    Guid Id,
    string LicensePlate,
    string Brand,
    string Color,
    CaptureType Type,
    DateTime CapturedAt,
    string? ImagePath = null
);
