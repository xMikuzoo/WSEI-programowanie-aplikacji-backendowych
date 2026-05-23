using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.Memory;

namespace Tests;

public class InMemoryParkingGateRepositoryTest
{
    private readonly InMemoryParkingGateRepository _repository = new();

    [Fact]
    public async Task FindByNameAsync_ShouldReturnSeededEntryGate()
    {
        var gate = await _repository.FindByNameAsync("Entry Gate");

        Assert.NotNull(gate);
        Assert.Equal(GateType.Entry, gate!.Type);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldBeCaseInsensitive()
    {
        var gate = await _repository.FindByNameAsync("exit gate");

        Assert.NotNull(gate);
        Assert.Equal(GateType.Exit, gate!.Type);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldReturnNull_WhenMissing()
    {
        var gate = await _repository.FindByNameAsync("Nonexistent Gate");

        Assert.Null(gate);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldFindAddedGate()
    {
        var added = new ParkingGate
        {
            Name = "VIP Gate",
            Type = GateType.Both,
            Location = "North",
            IsOperational = true
        };
        await _repository.AddAsync(added);

        var found = await _repository.FindByNameAsync("VIP Gate");

        Assert.NotNull(found);
        Assert.Equal(added.Id, found!.Id);
    }
}
