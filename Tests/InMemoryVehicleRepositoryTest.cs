using AppCore.Models;
using Infrastructure.Memory;

namespace Tests;

public class InMemoryVehicleRepositoryTest
{
    private readonly InMemoryVehicleRepository _repository;

    public InMemoryVehicleRepositoryTest()
    {
        _repository = new InMemoryVehicleRepository();
    }

    [Fact]
    public async Task FindByLicensePlateAsync_ShouldReturnVehicle_WhenExists()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "WI12345A",
            Brand = "Volkswagen",
            Color = "Silver"
        };
        await _repository.AddAsync(vehicle);

        // Act
        var result = await _repository.FindByLicensePlateAsync("WI12345A");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Volkswagen", result.Brand);
    }

    [Fact]
    public async Task FindByLicensePlateAsync_ShouldBeCaseInsensitive()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "ABC12345",
            Brand = "Audi",
            Color = "Black"
        };
        await _repository.AddAsync(vehicle);

        // Act
        var result = await _repository.FindByLicensePlateAsync("abc12345");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ABC12345", result.LicensePlate);
    }

    [Fact]
    public async Task FindByLicensePlateAsync_ShouldReturnNull_WhenNotExists()
    {
        // Act
        var result = await _repository.FindByLicensePlateAsync("NOTEXIST");

        // Assert
        Assert.Null(result);
    }
}
