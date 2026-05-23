namespace AppCore.Reports;

public record OccupancyReportRow(
    DateTime Hour,
    int ActiveSessions
);
