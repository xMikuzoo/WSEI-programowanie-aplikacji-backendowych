using AppCore.Models;

namespace AppCore.Repositories;

public interface ICameraCaptureRepository : IGenericRepository<CameraCapture>
{
    Task<IEnumerable<CameraCapture>> FindByLicensePlateAsync(string licensePlate);
    Task<IEnumerable<CameraCapture>> FindByGateNameAsync(string gateName);
}
