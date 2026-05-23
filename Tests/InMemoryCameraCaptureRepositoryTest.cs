using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.Memory;

namespace Tests;

public class InMemoryCameraCaptureRepositoryTest
{
    private readonly InMemoryCameraCaptureRepository _repository = new();

    private static CameraCapture MakeCapture(string plate, string gateName, DateTime when) => new()
    {
        GateName = gateName,
        LicensePlate = plate,
        DetectedBrand = "Toyota",
        DetectedColor = "Red",
        CapturedAt = when,
        Type = CaptureType.Entry
    };

    [Fact]
    public async Task FindByLicensePlateAsync_ReturnsCapturesOrderedDescByTime()
    {
        await _repository.AddAsync(MakeCapture("KR111", "Entry Gate", DateTime.UtcNow.AddHours(-2)));
        await _repository.AddAsync(MakeCapture("KR111", "Exit Gate", DateTime.UtcNow));
        await _repository.AddAsync(MakeCapture("KR222", "Entry Gate", DateTime.UtcNow));

        var result = (await _repository.FindByLicensePlateAsync("kr111")).ToList();

        Assert.Equal(2, result.Count);
        Assert.True(result[0].CapturedAt > result[1].CapturedAt);
    }

    [Fact]
    public async Task FindByGateNameAsync_ReturnsCapturesForOneGate()
    {
        await _repository.AddAsync(MakeCapture("KR111", "Entry Gate", DateTime.UtcNow));
        await _repository.AddAsync(MakeCapture("KR222", "Exit Gate", DateTime.UtcNow));

        var result = (await _repository.FindByGateNameAsync("Entry Gate")).ToList();

        Assert.Single(result);
        Assert.Equal("KR111", result[0].LicensePlate);
    }
}
