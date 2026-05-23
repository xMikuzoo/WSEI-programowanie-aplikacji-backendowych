using AppCore.DTOs;
using AppCore.Models.Enums;

namespace AppCore.Models;

public class CameraCapture : EntityBase
{
    public required string GateName { get; set; }
    public required string LicensePlate { get; set; }
    public required string DetectedBrand { get; set; }
    public required string DetectedColor { get; set; }
    public DateTime CapturedAt { get; set; }
    public string? ImagePath { get; set; }
    public CaptureType Type { get; set; }
    public string? CreatedByUserId { get; set; }
    public Guid? ParkingGateId { get; set; }

    public static implicit operator CameraCaptureDto(CameraCapture entity)
    {
        return new(
            entity.Id,
            entity.LicensePlate,
            entity.DetectedBrand,
            entity.DetectedColor,
            entity.Type,
            entity.CapturedAt,
            entity.ImagePath
        );
    }
}
