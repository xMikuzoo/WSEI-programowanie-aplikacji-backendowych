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
}
