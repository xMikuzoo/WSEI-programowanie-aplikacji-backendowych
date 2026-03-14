using AppCore.Models;

namespace AppCore.Repositories;

public interface IParkingSessionRepository : IGenericRepository<ParkingSession>
{
    Task<IEnumerable<ParkingSession>> FindByLicensePlateAsync(string licensePlate);
    Task<IEnumerable<ParkingSession>> FindActiveSessionsAsync();
    Task<IEnumerable<ParkingSession>> FindSessionHistoryByLicensePlateAsync(string licensePlate);
}
