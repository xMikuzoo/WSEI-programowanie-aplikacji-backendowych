using AppCore.Reports;

namespace AppCore.Services;

public interface IReportService
{
    Task<RevenueReport> GenerateRevenueAsync(DateTime from, DateTime to, ReportPeriod period);
    Task<OccupancyReport> GenerateOccupancyAsync(DateTime from, DateTime to);
    Task<SessionReport> GenerateSessionReportAsync(ReportFilter filter);
}
