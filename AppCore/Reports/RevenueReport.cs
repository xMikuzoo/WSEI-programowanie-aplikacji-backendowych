namespace AppCore.Reports;

public record RevenueReport(
    string Title,
    DateTime From,
    DateTime To,
    ReportPeriod Period,
    List<RevenueReportRow> Rows,
    decimal TotalRevenue,
    int TotalSessions
);
