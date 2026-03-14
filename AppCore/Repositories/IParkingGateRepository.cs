using AppCore.Models;

namespace AppCore.Repositories;

public interface IParkingGateRepository : IGenericRepository<ParkingGate>
{
    Task<ParkingGate?> FindByNameAsync(string name);
}
