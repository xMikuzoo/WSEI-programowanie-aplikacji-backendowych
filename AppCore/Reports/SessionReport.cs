namespace AppCore.Reports;

public record SessionReport(
    string Title,
    ReportFilter Filter,
    List<SessionReportRow> Rows,
    int TotalSessions,
    decimal TotalRevenue
);
