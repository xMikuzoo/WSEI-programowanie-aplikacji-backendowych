using AppCore.Models;
using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingTariffRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingTariff>(context.Tariffs), IParkingTariffRepository
{
    public Task<ParkingTariff?> FindActiveAsync() =>
        _set.FirstOrDefaultAsync(t => t.IsActive);
}
