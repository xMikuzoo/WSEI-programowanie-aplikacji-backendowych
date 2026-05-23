using System.Globalization;
using System.Text;
using AppCore.Reports;
using AppCore.Services.Export;

namespace Infrastructure.Reports;

public class CsvReportExporter : IReportExporter
{
    private const string Sep = ";";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public ReportFormat Format => ReportFormat.Csv;
    public string ContentType => "text/csv";
    public string FileExtension => ".csv";

    public byte[] Export(RevenueReport report)
    {
        var sb = new StringBuilder();
        sb.Append("# ").Append(report.Title).AppendLine();
        sb.AppendFormat(Inv, "# Range: {0:yyyy-MM-dd} to {1:yyyy-MM-dd} ({2})", report.From, report.To, report.Period).AppendLine();
        sb.AppendLine($"PeriodStart{Sep}SessionCount{Sep}Revenue");
        foreach (var row in report.Rows)
        {
            sb.Append(row.PeriodStart.ToString("yyyy-MM-dd", Inv))
              .Append(Sep)
              .Append(row.SessionCount.ToString(Inv))
              .Append(Sep)
              .Append(row.Revenue.ToString("F2", Inv))
              .AppendLine();
        }
        sb.AppendFormat(Inv, "TOTAL{0}{1}{0}{2}", Sep, report.TotalSessions, report.TotalRevenue.ToString("F2", Inv));
        sb.AppendLine();
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public byte[] Export(OccupancyReport report)
    {
        var sb = new StringBuilder();
        sb.Append("# ").Append(report.Title).AppendLine();
        sb.AppendFormat(Inv, "# Range: {0:yyyy-MM-dd HH:mm} to {1:yyyy-MM-dd HH:mm}", report.From, report.To).AppendLine();
        sb.AppendFormat(Inv, "# Peak: {0} sessions at {1:yyyy-MM-dd HH:mm}", report.PeakOccupancy, report.PeakHour).AppendLine();
        sb.AppendLine($"Hour{Sep}ActiveSessions");
        foreach (var row in report.Rows)
        {
            sb.Append(row.Hour.ToString("yyyy-MM-dd HH:mm", Inv))
              .Append(Sep)
              .Append(row.ActiveSessions.ToString(Inv))
              .AppendLine();
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public byte[] Export(SessionReport report)
    {
        var sb = new StringBuilder();
        sb.Append("# ").Append(report.Title).AppendLine();
        sb.AppendFormat(Inv, "# Range: {0:yyyy-MM-dd} to {1:yyyy-MM-dd}", report.Filter.From, report.Filter.To).AppendLine();
        if (!string.IsNullOrWhiteSpace(report.Filter.LicensePlate))
            sb.AppendLine($"# LicensePlate: {report.Filter.LicensePlate}");
        if (!string.IsNullOrWhiteSpace(report.Filter.GateName))
            sb.AppendLine($"# GateName: {report.Filter.GateName}");
        sb.AppendLine($"SessionId{Sep}LicensePlate{Sep}GateName{Sep}EntryTime{Sep}ExitTime{Sep}DurationMinutes{Sep}Fee{Sep}IsActive");
        foreach (var row in report.Rows)
        {
            sb.Append(row.SessionId).Append(Sep)
              .Append(Escape(row.LicensePlate)).Append(Sep)
              .Append(Escape(row.GateName)).Append(Sep)
              .Append(row.EntryTime.ToString("yyyy-MM-ddTHH:mm:ss", Inv)).Append(Sep)
              .Append(row.ExitTime?.ToString("yyyy-MM-ddTHH:mm:ss", Inv) ?? "").Append(Sep)
              .Append(row.Duration.HasValue ? ((int)row.Duration.Value.TotalMinutes).ToString(Inv) : "").Append(Sep)
              .Append(row.ParkingFee?.ToString("F2", Inv) ?? "").Append(Sep)
              .Append(row.IsActive ? "true" : "false")
              .AppendLine();
        }
        sb.AppendFormat(Inv, "TOTAL{0}{0}{0}{0}{0}{0}{1}", Sep, report.TotalRevenue.ToString("F2", Inv)).AppendLine();
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Escape(string value) =>
        value.Contains(';') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}
