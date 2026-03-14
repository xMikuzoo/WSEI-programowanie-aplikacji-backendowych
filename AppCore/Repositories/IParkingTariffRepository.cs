using AppCore.Models;

namespace AppCore.Repositories;

public interface IParkingTariffRepository : IGenericRepository<ParkingTariff>
{
    Task<ParkingTariff?> FindActiveAsync();
}
