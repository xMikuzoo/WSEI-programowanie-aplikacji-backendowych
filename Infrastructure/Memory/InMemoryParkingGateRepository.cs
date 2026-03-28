using AppCore.Models;
using AppCore.Models.Enums;
using AppCore.Repositories;

namespace Infrastructure.Memory;

public class InMemoryParkingGateRepository : MemoryGenericRepository<ParkingGate>, IParkingGateRepository
{
    public InMemoryParkingGateRepository()
    {
        var gate = new ParkingGate()
        {
            Id = Guid.NewGuid(),
            Name = "Entry Gate",
            Type = GateType.Entry,
            Location = "Main Gate",
            IsOperational = false
        };
        _data.Add(gate.Id, gate);
            gate = new ParkingGate()
            {
                Id = Guid.NewGuid(),
                Name = "Exit Gate",
                Type = GateType.Exit,
                Location = "Main Gate",
                IsOperational = false
            };
        _data.Add(gate.Id, gate);
    }
    public Task<ParkingGate?> FindByNameAsync(string name)
    {
        var gate = _data.Values.FirstOrDefault(g =>
            g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(gate);
    }
}
