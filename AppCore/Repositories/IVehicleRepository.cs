using AppCore.Models;

namespace AppCore.Repositories;

public interface IVehicleRepository : IGenericRepository<Vehicle>
{
    Task<Vehicle?> FindByLicensePlateAsync(string licensePlate);
}
