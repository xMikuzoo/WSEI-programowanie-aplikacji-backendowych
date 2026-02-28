using AppCore.models;
using AppCore.ValueObjects;

namespace AppCore.Repositories;

public interface ICarRepository: IGenericRepository<Car>
{
    Task<Car?> FindByPlateNumberAsync(string plateNumber);
}