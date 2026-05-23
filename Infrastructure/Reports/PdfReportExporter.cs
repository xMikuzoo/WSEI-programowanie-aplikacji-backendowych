using System.Globalization;
using AppCore.Reports;
using AppCore.Services.Export;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Reports;

public class PdfReportExporter : IReportExporter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public ReportFormat Format => ReportFormat.Pdf;
    public string ContentType => "application/pdf";
    public string FileExtension => ".pdf";

    public byte[] Export(RevenueReport report) =>
        BuildDocument(report.Title,
            $"Range: {report.From:yyyy-MM-dd} to {report.To:yyyy-MM-dd} ({report.Period})",
            new[] { "Period start", "Sessions", "Revenue" },
            report.Rows.Select(r => new[]
            {
                r.PeriodStart.ToString("yyyy-MM-dd", Inv),
                r.SessionCount.ToString(Inv),
                r.Revenue.ToString("F2", Inv) + " PLN"
            }),
            $"Total: {report.TotalSessions} sessions, {report.TotalRevenue.ToString("F2", Inv)} PLN");

    public byte[] Export(OccupancyReport report) =>
        BuildDocument(report.Title,
            $"Range: {report.From:yyyy-MM-dd HH:mm} to {report.To:yyyy-MM-dd HH:mm}",
            new[] { "Hour", "Active sessions" },
            report.Rows.Select(r => new[]
            {
                r.Hour.ToString("yyyy-MM-dd HH:mm", Inv),
                r.ActiveSessions.ToString(Inv)
            }),
            $"Peak: {report.PeakOccupancy} sessions at {report.PeakHour?.ToString("yyyy-MM-dd HH:mm", Inv) ?? "n/a"}");

    public byte[] Export(SessionReport report) =>
        BuildDocument(report.Title,
            $"Range: {report.Filter.From:yyyy-MM-dd} to {report.Filter.To:yyyy-MM-dd}"
                + (string.IsNullOrWhiteSpace(report.Filter.LicensePlate) ? "" : $", plate={report.Filter.LicensePlate}")
                + (string.IsNullOrWhiteSpace(report.Filter.GateName) ? "" : $", gate={report.Filter.GateName}"),
            new[] { "Plate", "Gate", "Entry", "Exit", "Duration", "Fee" },
            report.Rows.Select(r => new[]
            {
                r.LicensePlate,
                r.GateName,
                r.EntryTime.ToString("MM-dd HH:mm", Inv),
                r.ExitTime?.ToString("MM-dd HH:mm", Inv) ?? "—",
                r.Duration.HasValue ? $"{(int)r.Duration.Value.TotalMinutes} min" : "—",
                r.ParkingFee?.ToString("F2", Inv) + " PLN" ?? "—"
            }),
            $"Total sessions: {report.TotalSessions}, revenue: {report.TotalRevenue.ToString("F2", Inv)} PLN");

    private static byte[] BuildDocument(
        string title,
        string subtitle,
        string[] headers,
        IEnumerable<string[]> rows,
        string footer)
    {
        var rowsList = rows.ToList();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(t => t.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text(title).FontSize(18).Bold();
                    col.Item().Text(subtitle).FontSize(10).FontColor(Colors.Grey.Darken2);
                });

                page.Content().PaddingVertical(0.5f, Unit.Centimetre).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        foreach (var _ in headers) c.RelativeColumn();
                    });

                    table.Header(h =>
                    {
                        foreach (var header in headers)
                            h.Cell().Element(HeaderCell).Text(header).Bold();

                        static IContainer HeaderCell(IContainer c) =>
                            c.DefaultTextStyle(x => x.SemiBold())
                             .PaddingVertical(5)
                             .BorderBottom(1)
                             .BorderColor(Colors.Black);
                    });

                    foreach (var row in rowsList)
                    {
                        foreach (var cell in row)
                            table.Cell().Element(BodyCell).Text(cell);
                    }

                    static IContainer BodyCell(IContainer c) =>
                        c.PaddingVertical(3)
                         .BorderBottom(1)
                         .BorderColor(Colors.Grey.Lighten3);
                });

                page.Footer().AlignCenter().Text(footer).FontSize(10).Bold();
            });
        }).GeneratePdf();
    }
}
