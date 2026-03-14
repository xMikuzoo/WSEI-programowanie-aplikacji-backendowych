namespace AppCore.DTOs;

public record ActiveParkingSessionDto(
    Guid SessionId,
    string LicensePlate,
    string Brand,
    string Color,
    string GateName,
    DateTime EntryTime,
    TimeSpan Duration
);
