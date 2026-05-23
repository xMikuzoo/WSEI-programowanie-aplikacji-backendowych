namespace AppCore.Reports;

public record OccupancyReport(
    string Title,
    DateTime From,
    DateTime To,
    List<OccupancyReportRow> Rows,
    int PeakOccupancy,
    DateTime? PeakHour
);
