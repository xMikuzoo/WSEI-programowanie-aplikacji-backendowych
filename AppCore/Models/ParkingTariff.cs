namespace AppCore.Models;

public class ParkingTariff : EntityBase
{
    public required string Name { get; set; }
    public TimeSpan FreeParkingDuration { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyMaxRate { get; set; }
    public bool IsActive { get; set; } = true;
}
