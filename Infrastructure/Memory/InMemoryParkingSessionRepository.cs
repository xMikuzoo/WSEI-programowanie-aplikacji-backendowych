using AppCore.Models;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryParkingSessionRepository : MemoryGenericRepository<ParkingSession>, IParkingSessionRepository
{
    public Task<IEnumerable<ParkingSession>> FindByLicensePlateAsync(string licensePlate)
    {
        var sessions = _data.Values
            .Where(s => s.Vehicle != null &&
                        s.Vehicle.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Task.FromResult<IEnumerable<ParkingSession>>(sessions);
    }

    public Task<IEnumerable<ParkingSession>> FindActiveSessionsAsync()
    {
        var sessions = _data.Values.Where(s => s.IsActive).ToList();
        return Task.FromResult<IEnumerable<ParkingSession>>(sessions);
    }

    public Task<IEnumerable<ParkingSession>> FindSessionHistoryByLicensePlateAsync(string licensePlate)
    {
        var sessions = _data.Values
            .Where(s => s.Vehicle != null &&
                        s.Vehicle.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase) &&
                        !s.IsActive)
            .OrderByDescending(s => s.EntryTime)
            .ToList();
        return Task.FromResult<IEnumerable<ParkingSession>>(sessions);
    }

    public Task<IEnumerable<ParkingSession>> FindCompletedBetweenAsync(DateTime from, DateTime to)
    {
        var sessions = _data.Values
            .Where(s => s.ExitTime != null && s.ExitTime >= from && s.ExitTime <= to)
            .OrderBy(s => s.ExitTime)
            .ToList();
        return Task.FromResult<IEnumerable<ParkingSession>>(sessions);
    }

    public Task<IEnumerable<ParkingSession>> FindOverlappingAsync(DateTime from, DateTime to)
    {
        var sessions = _data.Values
            .Where(s => s.EntryTime <= to && (s.ExitTime == null || s.ExitTime >= from))
            .ToList();
        return Task.FromResult<IEnumerable<ParkingSession>>(sessions);
    }
}
