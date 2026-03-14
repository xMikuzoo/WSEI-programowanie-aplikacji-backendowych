using AppCore.Models;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryParkingGateRepository : MemoryGenericRepository<ParkingGate>, IParkingGateRepository
{
    public Task<ParkingGate?> FindByNameAsync(string name)
    {
        var gate = _data.Values.FirstOrDefault(g =>
            g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(gate);
    }
}
