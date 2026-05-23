using AppCore.DTOs;

namespace AppCore.Models;

public class ParkingTariff : EntityBase
{
    public required string Name { get; init; }
    public TimeSpan FreeParkingDuration { get; init; }
    public required decimal HourlyRate { get; init; }
    public required decimal DailyMaxRate { get; init; }
    public bool IsActive { get; set; }

    public static implicit operator ParkingTariffDto(ParkingTariff entity) =>
        new (
            entity.Id,
            entity.Name,
            entity.FreeParkingDuration,
            entity.HourlyRate,
            entity.DailyMaxRate,
            entity.IsActive
        );
}