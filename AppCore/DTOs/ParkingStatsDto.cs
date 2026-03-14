namespace AppCore.DTOs;

public record ParkingStatsDto(
    int ActiveVehicles,
    decimal TodayRevenue,
    int TodayEntryCount,
    int TodayExitCount
);
