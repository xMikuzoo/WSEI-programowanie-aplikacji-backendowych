using AppCore.Models;
using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfParkingGateRepository(ParkingDbContext context)
    : EfGenericRepository<ParkingGate>(context.Gates), IParkingGateRepository
{
    public Task<ParkingGate?> FindByNameAsync(string name) =>
        _set.Include(g => g.CameraCaptures)
            .FirstOrDefaultAsync(g => g.Name == name);
}
