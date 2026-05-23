using AppCore.Models.Enums;
using AppCore.DTOs;

namespace AppCore.Models;

public class ParkingGate : EntityBase
{
    public required string Name { get; set; }
    public GateType Type { get; set; }
    public required string Location { get; set; }
    public bool IsOperational { get; set; } = true;
    public string? CreatedByUserId { get; set; }
    public ICollection<CameraCapture> CameraCaptures { get; set; } = new List<CameraCapture>();

    public static implicit operator ParkingGateDto(ParkingGate entity)
    {
        return new(
            entity.Id,
            entity.Name,
            entity.Type.ToString(),
            entity.Location,
            entity.IsOperational
        );
    }
}
