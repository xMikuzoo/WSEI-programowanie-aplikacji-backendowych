using AppCore.ValueObjects;

namespace AppCore.models;

public class Car
{
    public int Id { get; init; }
    public required PlateNumber PlateNumber { get; set; }
    public DateTime? EntryAt { get; set; }
    public DateTime? ExitAt { get; set; }
}