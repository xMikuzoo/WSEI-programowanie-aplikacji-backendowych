using AppCore.Reports;

namespace AppCore.Services.Export;

public interface IReportExporter
{
    ReportFormat Format { get; }
    string ContentType { get; }
    string FileExtension { get; }

    byte[] Export(RevenueReport report);
    byte[] Export(OccupancyReport report);
    byte[] Export(SessionReport report);
}
