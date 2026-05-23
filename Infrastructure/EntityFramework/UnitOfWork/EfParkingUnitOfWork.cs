using AppCore.Repositories;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.UnitOfWork;

public class EfParkingUnitOfWork(
    IVehicleRepository vehicles,
    IParkingGateRepository gates,
    IParkingSessionRepository sessions,
    IParkingTariffRepository tariffs,
    ICameraCaptureRepository cameraCaptures,
    ParkingDbContext context) : IParkingUnitOfWork, IAsyncDisposable
{
    public IVehicleRepository Vehicles => vehicles;
    public IParkingGateRepository Gates => gates;
    public IParkingSessionRepository Sessions => sessions;
    public IParkingTariffRepository Tariffs => tariffs;
    public ICameraCaptureRepository CameraCaptures => cameraCaptures;

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();

    public Task BeginTransactionAsync() => context.Database.BeginTransactionAsync();

    public Task CommitTransactionAsync() => context.Database.CommitTransactionAsync();

    public Task RollbackTransactionAsync() => context.Database.RollbackTransactionAsync();

    public ValueTask DisposeAsync() => context.DisposeAsync();
}
