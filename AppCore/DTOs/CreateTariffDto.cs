namespace AppCore.DTOs;

public record CreateTariffDto(
    string Name,
    TimeSpan FreeParkingDuration,
    decimal HourlyRate,
    decimal DailyMaxRate
);
