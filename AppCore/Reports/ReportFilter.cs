namespace AppCore.Reports;

public record ReportFilter(
    DateTime From,
    DateTime To,
    string? LicensePlate = null,
    string? GateName = null
);
