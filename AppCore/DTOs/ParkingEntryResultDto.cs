namespace AppCore.DTOs;

public record ParkingEntryResultDto(
    Guid SessionId,
    string LicensePlate,
    string GateName,
    DateTime EntryTime,
    string Message
);
