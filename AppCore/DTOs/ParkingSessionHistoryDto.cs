namespace AppCore.DTOs;

public record ParkingSessionHistoryDto(
    Guid SessionId,
    string LicensePlate,
    string Brand,
    string Color,
    string GateName,
    DateTime EntryTime,
    DateTime? ExitTime,
    TimeSpan? Duration,
    decimal? ParkingFee
);
