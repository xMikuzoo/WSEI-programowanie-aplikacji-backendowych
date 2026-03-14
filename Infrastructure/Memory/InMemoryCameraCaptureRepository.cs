using AppCore.Models;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryCameraCaptureRepository : MemoryGenericRepository<CameraCapture>, ICameraCaptureRepository
{
    public Task<IEnumerable<CameraCapture>> FindByLicensePlateAsync(string licensePlate)
    {
        var captures = _data.Values
            .Where(c => c.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.CapturedAt)
            .ToList();
        return Task.FromResult<IEnumerable<CameraCapture>>(captures);
    }

    public Task<IEnumerable<CameraCapture>> FindByGateNameAsync(string gateName)
    {
        var captures = _data.Values
            .Where(c => c.GateName.Equals(gateName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.CapturedAt)
            .ToList();
        return Task.FromResult<IEnumerable<CameraCapture>>(captures);
    }
}
