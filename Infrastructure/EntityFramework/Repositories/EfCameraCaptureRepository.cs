using AppCore.Models;
using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfCameraCaptureRepository(ParkingDbContext context)
    : EfGenericRepository<CameraCapture>(context.CameraCaptures), ICameraCaptureRepository
{
    public async Task<IEnumerable<CameraCapture>> FindByLicensePlateAsync(string licensePlate)
    {
        var upper = licensePlate.ToUpper();
        return await _set.Where(c => c.LicensePlate.ToUpper() == upper)
            .OrderByDescending(c => c.CapturedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<CameraCapture>> FindByGateNameAsync(string gateName) =>
        await _set.Where(c => c.GateName == gateName)
            .OrderByDescending(c => c.CapturedAt)
            .ToListAsync();
}
