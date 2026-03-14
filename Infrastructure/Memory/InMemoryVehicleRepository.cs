using AppCore.Models;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryVehicleRepository : MemoryGenericRepository<Vehicle>, IVehicleRepository
{
    public Task<Vehicle?> FindByLicensePlateAsync(string licensePlate)
    {
        var vehicle = _data.Values.FirstOrDefault(v =>
            v.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(vehicle);
    }
}
