using AppCore.Exceptions;
using AppCore.Models;
using AppCore.Reports;
using AppCore.Repositories;

namespace AppCore.Services;

public class ReportService(IParkingUnitOfWork unit) : IReportService
{
    private static readonly TimeSpan MaxRange = TimeSpan.FromDays(366);

    public async Task<RevenueReport> GenerateRevenueAsync(DateTime from, DateTime to, ReportPeriod period)
    {
        EnsureValidRange(from, to);

        var sessions = (await unit.Sessions.FindCompletedBetweenAsync(from, to)).ToList();

        var rows = period switch
        {
            ReportPeriod.Daily => sessions
                .GroupBy(s => s.ExitTime!.Value.Date)
                .OrderBy(g => g.Key)
                .Select(g => new RevenueReportRow(
                    g.Key,
                    g.Count(),
                    g.Sum(s => s.ParkingFee ?? 0m)))
                .ToList(),
            ReportPeriod.Monthly => sessions
                .GroupBy(s => new DateTime(s.ExitTime!.Value.Year, s.ExitTime.Value.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new RevenueReportRow(
                    g.Key,
                    g.Count(),
                    g.Sum(s => s.ParkingFee ?? 0m)))
                .ToList(),
            _ => new List<RevenueReportRow>()
        };

        return new RevenueReport(
            Title: $"Revenue report ({period})",
            From: from,
            To: to,
            Period: period,
            Rows: rows,
            TotalRevenue: rows.Sum(r => r.Revenue),
            TotalSessions: rows.Sum(r => r.SessionCount)
        );
    }

    public async Task<OccupancyReport> GenerateOccupancyAsync(DateTime from, DateTime to)
    {
        EnsureValidRange(from, to);

        var sessions = (await unit.Sessions.FindOverlappingAsync(from, to)).ToList();

        var rangeStart = new DateTime(from.Year, from.Month, from.Day, from.Hour, 0, 0, from.Kind);
        var rangeEnd = new DateTime(to.Year, to.Month, to.Day, to.Hour, 0, 0, to.Kind);

        var rows = new List<OccupancyReportRow>();
        for (var hour = rangeStart; hour <= rangeEnd; hour = hour.AddHours(1))
        {
            var count = sessions.Count(s =>
                s.EntryTime <= hour && (s.ExitTime == null || s.ExitTime > hour));
            rows.Add(new OccupancyReportRow(hour, count));
        }

        var peak = rows.OrderByDescending(r => r.ActiveSessions).FirstOrDefault();

        return new OccupancyReport(
            Title: "Occupancy report (hourly)",
            From: from,
            To: to,
            Rows: rows,
            PeakOccupancy: peak?.ActiveSessions ?? 0,
            PeakHour: peak?.Hour
        );
    }

    public async Task<SessionReport> GenerateSessionReportAsync(ReportFilter filter)
    {
        EnsureValidRange(filter.From, filter.To);

        IEnumerable<ParkingSession> sessions;
        if (!string.IsNullOrWhiteSpace(filter.LicensePlate))
        {
            sessions = await unit.Sessions.FindByLicensePlateAsync(filter.LicensePlate);
            sessions = sessions.Where(s => s.EntryTime >= filter.From && s.EntryTime <= filter.To);
        }
        else
        {
            sessions = (await unit.Sessions.FindAllAsync())
                .Where(s => s.EntryTime >= filter.From && s.EntryTime <= filter.To);
        }

        if (!string.IsNullOrWhiteSpace(filter.GateName))
        {
            sessions = sessions.Where(s => string.Equals(
                s.GateName, filter.GateName, StringComparison.OrdinalIgnoreCase));
        }

        var rows = sessions
            .OrderByDescending(s => s.EntryTime)
            .Select(s => new SessionReportRow(
                s.Id,
                s.Vehicle?.LicensePlate ?? "(unknown)",
                s.GateName,
                s.EntryTime,
                s.ExitTime,
                s.ExitTime.HasValue ? s.ExitTime - s.EntryTime : null,
                s.ParkingFee,
                s.IsActive))
            .ToList();

        return new SessionReport(
            Title: "Session report",
            Filter: filter,
            Rows: rows,
            TotalSessions: rows.Count,
            TotalRevenue: rows.Sum(r => r.ParkingFee ?? 0m)
        );
    }

    private static void EnsureValidRange(DateTime from, DateTime to)
    {
        if (from > to)
            throw new InvalidReportRangeException(
                $"From ({from:O}) must be before or equal to To ({to:O}).");
        if (to - from > MaxRange)
            throw new InvalidReportRangeException(
                $"Range exceeds maximum of {MaxRange.TotalDays} days.");
    }
}
