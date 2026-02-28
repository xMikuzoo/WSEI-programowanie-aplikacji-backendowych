namespace AppCore.Repositories;

public interface IGenericRepository<T>
{
     Task<T?> FindByIdAsync(int id);
     Task<IEnumerable<T>> GetAllAsync();
     Task<T> AddAsync(T entity);
     Task<T> UpdateAsync(T entity);
     Task DeleteByIdAsync(int id);
}