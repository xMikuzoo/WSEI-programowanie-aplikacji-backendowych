using AppCore.Models;
using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingSessionRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingSession>(context.Sessions), IParkingSessionRepository
{
    public async Task<IEnumerable<ParkingSession>> FindByLicensePlateAsync(string licensePlate)
    {
        var upper = licensePlate.ToUpper();
        return await _set.Include(s => s.Vehicle)
            .Where(s => s.Vehicle != null && s.Vehicle.LicensePlate.ToUpper() == upper)
            .ToListAsync();
    }

    public async Task<IEnumerable<ParkingSession>> FindActiveSessionsAsync() =>
        await _set.Include(s => s.Vehicle).Where(s => s.IsActive).ToListAsync();

    public async Task<IEnumerable<ParkingSession>> FindSessionHistoryByLicensePlateAsync(string licensePlate)
    {
        var upper = licensePlate.ToUpper();
        return await _set.Include(s => s.Vehicle)
            .Where(s => s.Vehicle != null && s.Vehicle.LicensePlate.ToUpper() == upper && !s.IsActive)
            .OrderByDescending(s => s.EntryTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<ParkingSession>> FindCompletedBetweenAsync(DateTime from, DateTime to) =>
        await _set.Include(s => s.Vehicle)
            .Where(s => s.ExitTime != null && s.ExitTime >= from && s.ExitTime <= to)
            .OrderBy(s => s.ExitTime)
            .ToListAsync();

    public async Task<IEnumerable<ParkingSession>> FindOverlappingAsync(DateTime from, DateTime to) =>
        await _set.Include(s => s.Vehicle)
            .Where(s => s.EntryTime <= to && (s.ExitTime == null || s.ExitTime >= from))
            .ToListAsync();
}
