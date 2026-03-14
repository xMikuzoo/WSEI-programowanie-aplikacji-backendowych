namespace AppCore.DTOs;

public record ParkingExitResultDto(
    Guid SessionId,
    string LicensePlate,
    string GateName,
    DateTime EntryTime,
    DateTime ExitTime,
    TimeSpan Duration,
    decimal ParkingFee,
    string Message
);
