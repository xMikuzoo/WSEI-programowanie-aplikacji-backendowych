using AppCore.Models;
using Infrastructure.Memory;

namespace Tests;

public class InMemoryParkingSessionRepositoryTest
{
    private readonly InMemoryParkingSessionRepository _repository = new();

    private static Vehicle MakeVehicle(string plate) => new()
    {
        LicensePlate = plate,
        Brand = "Toyota",
        Color = "Red"
    };

    [Fact]
    public async Task FindByLicensePlateAsync_ShouldMatchByPlate()
    {
        var vehicle = MakeVehicle("KR12345");
        await _repository.AddAsync(new ParkingSession
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow.AddHours(-1)
        });

        var result = await _repository.FindByLicensePlateAsync("KR12345");

        Assert.Single(result);
    }

    [Fact]
    public async Task FindActiveSessionsAsync_ShouldReturnOnlyActive()
    {
        var vehicle = MakeVehicle("KR99999");
        await _repository.AddAsync(new ParkingSession
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow,
            IsActive = true
        });
        await _repository.AddAsync(new ParkingSession
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow.AddDays(-1),
            ExitTime = DateTime.UtcNow.AddHours(-23),
            IsActive = false
        });

        var active = await _repository.FindActiveSessionsAsync();

        Assert.Single(active);
    }

    [Fact]
    public async Task FindSessionHistoryByLicensePlateAsync_ShouldReturnClosedSessionsOrderedDesc()
    {
        var vehicle = MakeVehicle("KR55555");
        var older = new ParkingSession
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow.AddDays(-2),
            IsActive = false
        };
        var newer = new ParkingSession
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow.AddHours(-3),
            IsActive = false
        };
        await _repository.AddAsync(older);
        await _repository.AddAsync(newer);

        var history = (await _repository.FindSessionHistoryByLicensePlateAsync("KR55555")).ToList();

        Assert.Equal(2, history.Count);
        Assert.Equal(newer.Id, history.First().Id);
    }
}
