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
        await SeedHistoricalSessionsAsync();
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

    private async Task SeedHistoricalSessionsAsync()
    {
        // Skip if we already have closed sessions (idempotent across restarts).
        if (await context.Sessions.AnyAsync(s => !s.IsActive)) return;

        var vehicles = await context.Vehicles.ToListAsync();
        if (vehicles.Count == 0) return;

        var gates = new[] { "Entry Gate", "Exit Gate" };
        // Peak-hour distribution (more weight on 8-10 and 16-18, less for the rest of the day).
        var hourPool = new[]
        {
            8, 8, 9, 9, 10,           // morning peak
            12, 13, 14,                // midday
            16, 17, 17, 18, 18,        // afternoon peak
            20, 22                     // evening / night
        };
        var rng = new Random(42);
        var now = DateTime.UtcNow;

        var historical = new List<ParkingSession>();
        for (var i = 0; i < 18; i++)
        {
            var daysAgo = rng.Next(1, 30);
            var hour = hourPool[rng.Next(hourPool.Length)];
            var minute = rng.Next(0, 60);
            var entry = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0, DateTimeKind.Utc)
                .AddDays(-daysAgo);

            var durationMinutes = rng.Next(30, 6 * 60); // 30 min - 6 h
            var exit = entry.AddMinutes(durationMinutes);

            var hours = durationMinutes / 60m;
            var fee = Math.Min(50m, Math.Round(hours * 5m, 2)); // 5 PLN/h, capped at 50 PLN/day

            var vehicle = vehicles[rng.Next(vehicles.Count)];

            historical.Add(new ParkingSession
            {
                VehicleId = vehicle.Id,
                GateName = gates[rng.Next(gates.Length)],
                EntryTime = entry,
                ExitTime = exit,
                ParkingFee = fee,
                IsActive = false
            });
        }

        context.Sessions.AddRange(historical);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} historical closed sessions.", historical.Count);
    }
}
