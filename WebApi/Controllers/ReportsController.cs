using AppCore.Authorization;
using AppCore.Reports;
using AppCore.Services;
using AppCore.Services.Export;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = nameof(AppPolicies.ManagerOnly))]
public class ReportsController(
    IReportService reports,
    IEnumerable<IReportExporter> exporters) : ControllerBase
{
    [HttpGet("revenue")]
    public async Task<IActionResult> Revenue(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] ReportPeriod period = ReportPeriod.Daily,
        [FromQuery] ReportFormat format = ReportFormat.Json)
    {
        var report = await reports.GenerateRevenueAsync(from, to, period);
        return ReturnReport(report, format, exporter => exporter.Export(report));
    }

    [HttpGet("occupancy")]
    public async Task<IActionResult> Occupancy(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] ReportFormat format = ReportFormat.Json)
    {
        var report = await reports.GenerateOccupancyAsync(from, to);
        return ReturnReport(report, format, exporter => exporter.Export(report));
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> Sessions(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] string? licensePlate = null,
        [FromQuery] string? gateName = null,
        [FromQuery] ReportFormat format = ReportFormat.Json)
    {
        var report = await reports.GenerateSessionReportAsync(
            new ReportFilter(from, to, licensePlate, gateName));
        return ReturnReport(report, format, exporter => exporter.Export(report));
    }

    private IActionResult ReturnReport<T>(T report, ReportFormat format, Func<IReportExporter, byte[]> export)
    {
        if (format == ReportFormat.Json)
            return Ok(report);

        var exporter = exporters.SingleOrDefault(e => e.Format == format)
            ?? throw new InvalidOperationException($"No exporter for format {format}.");
        var bytes = export(exporter);
        return File(bytes, exporter.ContentType, $"report{exporter.FileExtension}");
    }
}
