using AppCore.Models.Enums;

namespace AppCore.Models;

public class ParkingGate : EntityBase
{
    public required string Name { get; set; }
    public GateType Type { get; set; }
    public required string Location { get; set; }
    public bool IsOperational { get; set; } = true;
}
