namespace AppCore.Reports;

public record RevenueReportRow(
    DateTime PeriodStart,
    int SessionCount,
    decimal Revenue
);
