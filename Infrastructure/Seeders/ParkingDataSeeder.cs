using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Seeders;

public class ParkingDataSeeder(
    ParkingDbContext context,
    ILogger<ParkingDataSeeder> logger) : IDataSeeder
{
    public int Order => 2;

    public async Task SeedAsync()
    {
        await SeedVehiclesAsync();
        await SeedCameraCapturesAsync();
        await SeedSessionsAsync();
    }

    private async Task SeedVehiclesAsync()
    {
        if (await context.Vehicles.AnyAsync()) return;

        context.Vehicles.AddRange(
            new Vehicle { Id = Guid.Parse("AAAA1111-0000-0000-0000-000000000001"), LicensePlate = "KR12345", Brand = "Toyota", Color = "Red" },
            new Vehicle { Id = Guid.Parse("AAAA1111-0000-0000-0000-000000000002"), LicensePlate = "WA98765", Brand = "BMW", Color = "Black" }
        );
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded sample vehicles.");
    }

    private async Task SeedCameraCapturesAsync()
    {
        if (await context.CameraCaptures.AnyAsync()) return;

        var entryGate = await context.Gates.FirstOrDefaultAsync(g => g.Name == "Entry Gate");
        if (entryGate is null) return;

        context.CameraCaptures.Add(new CameraCapture
        {
            GateName = entryGate.Name,
            LicensePlate = "KR12345",
            DetectedBrand = "Toyota",
            DetectedColor = "Red",
            CapturedAt = DateTime.UtcNow.AddHours(-1),
            Type = CaptureType.Entry,
            ParkingGateId = entryGate.Id
        });
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded sample camera captures.");
    }

    private async Task SeedSessionsAsync()
    {
        if (await context.Sessions.AnyAsync()) return;

        var vehicle = await context.Vehicles.FirstOrDefaultAsync(v => v.LicensePlate == "KR12345");
        if (vehicle is null) return;

        context.Sessions.Add(new ParkingSession
        {
            VehicleId = vehicle.Id,
            GateName = "Entry Gate",
            EntryTime = DateTime.UtcNow.AddHours(-1),
            IsActive = true
        });
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded sample active session.");
    }
}
