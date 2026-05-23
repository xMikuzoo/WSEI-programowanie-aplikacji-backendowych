namespace AppCore.Reports;

public record SessionReportRow(
    Guid SessionId,
    string LicensePlate,
    string GateName,
    DateTime EntryTime,
    DateTime? ExitTime,
    TimeSpan? Duration,
    decimal? ParkingFee,
    bool IsActive
);
