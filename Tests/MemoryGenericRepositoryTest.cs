using AppCore.Models;
using Infrastructure.Memory;

namespace Tests;

public class MemoryGenericRepositoryTest
{
    private readonly MemoryGenericRepository<Vehicle> _repository;

    public MemoryGenericRepositoryTest()
    {
        _repository = new MemoryGenericRepository<Vehicle>();
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntity()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "ABC12345",
            Brand = "Toyota",
            Color = "Red"
        };

        // Act
        var result = await _repository.AddAsync(vehicle);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(vehicle.Id, result.Id);
        Assert.Equal("ABC12345", result.LicensePlate);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnEntity_WhenExists()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "XYZ98765",
            Brand = "Honda",
            Color = "Blue"
        };
        await _repository.AddAsync(vehicle);

        // Act
        var result = await _repository.FindByIdAsync(vehicle.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(vehicle.Id, result.Id);
        Assert.Equal("XYZ98765", result.LicensePlate);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Act
        var result = await _repository.FindByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnAllEntities()
    {
        // Arrange
        var vehicle1 = new Vehicle { LicensePlate = "AAA11111", Brand = "Ford", Color = "White" };
        var vehicle2 = new Vehicle { LicensePlate = "BBB22222", Brand = "BMW", Color = "Black" };
        await _repository.AddAsync(vehicle1);
        await _repository.AddAsync(vehicle2);

        // Act
        var result = await _repository.FindAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task FindPagedAsync_ShouldReturnPagedResults()
    {
        // Arrange
        for (int i = 0; i < 10; i++)
        {
            await _repository.AddAsync(new Vehicle
            {
                LicensePlate = $"PLT{i:D5}",
                Brand = "Test",
                Color = "Color"
            });
        }

        // Act
        var page1 = await _repository.FindPagedAsync(1, 3);
        var page2 = await _repository.FindPagedAsync(2, 3);

        // Assert
        Assert.Equal(3, page1.Items.Count);
        Assert.Equal(3, page2.Items.Count);
        Assert.Equal(10, page1.TotalCount);
        Assert.Equal(4, page1.TotalPages);
        Assert.True(page1.HasNext);
        Assert.False(page1.HasPrevious);
        Assert.True(page2.HasPrevious);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntity()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "UPD12345",
            Brand = "Mazda",
            Color = "Green"
        };
        await _repository.AddAsync(vehicle);

        // Act
        vehicle.Color = "Yellow";
        var result = await _repository.UpdateAsync(vehicle);

        // Assert
        Assert.Equal("Yellow", result.Color);
        var fetched = await _repository.FindByIdAsync(vehicle.Id);
        Assert.Equal("Yellow", fetched!.Color);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenEntityNotFound()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "NOT12345",
            Brand = "None",
            Color = "None"
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _repository.UpdateAsync(vehicle));
    }

    [Fact]
    public async Task RemoveByIdAsync_ShouldRemoveEntity()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            LicensePlate = "DEL12345",
            Brand = "Delete",
            Color = "Test"
        };
        await _repository.AddAsync(vehicle);

        // Act
        await _repository.RemoveByIdAsync(vehicle.Id);

        // Assert
        var result = await _repository.FindByIdAsync(vehicle.Id);
        Assert.Null(result);
    }
}
