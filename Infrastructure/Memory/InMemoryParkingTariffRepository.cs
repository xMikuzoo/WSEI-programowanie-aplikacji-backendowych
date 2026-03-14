using AppCore.Models;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryParkingTariffRepository : MemoryGenericRepository<ParkingTariff>, IParkingTariffRepository
{
    public Task<ParkingTariff?> FindActiveAsync()
    {
        var tariff = _data.Values.FirstOrDefault(t => t.IsActive);
        return Task.FromResult(tariff);
    }
}
