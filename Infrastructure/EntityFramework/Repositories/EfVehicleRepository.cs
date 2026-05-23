using AppCore.Models;
using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfVehicleRepository(ParkingDbContext context)
    : EfGenericRepository<Vehicle>(context.Vehicles), IVehicleRepository
{
    public Task<Vehicle?> FindByLicensePlateAsync(string licensePlate) =>
        _set.FirstOrDefaultAsync(v => v.LicensePlate.ToUpper() == licensePlate.ToUpper());
}
