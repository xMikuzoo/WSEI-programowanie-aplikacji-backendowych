using AppCore.Models.Enums;

namespace AppCore.DTOs;

public record CreateCameraCaptureDto(
    string LicensePlate,
    string Brand,
    string Color,
    CaptureType Type,
    string? ImagePath = null
);
