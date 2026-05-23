using AppCore.Models;
using AppCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfGenericRepository<T>(DbSet<T> set) : IGenericRepository<T>
    where T : EntityBase
{
    protected readonly DbSet<T> _set = set;

    public async Task<T?> FindByIdAsync(Guid id) => await _set.FindAsync(id);

    public async Task<IEnumerable<T>> FindAllAsync() => await _set.ToListAsync();

    public async Task<PagedResult<T>> FindPagedAsync(int page, int pageSize)
    {
        var totalCount = await _set.CountAsync();
        var items = await _set
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PagedResult<T>(items, totalCount, page, pageSize);
    }

    public async Task<T> AddAsync(T entity)
    {
        var entry = await _set.AddAsync(entity);
        return entry.Entity;
    }

    public Task<T> UpdateAsync(T entity)
    {
        var entry = _set.Update(entity);
        return Task.FromResult(entry.Entity);
    }

    public async Task RemoveByIdAsync(Guid id)
    {
        var entity = await _set.FindAsync(id);
        if (entity is null) return;
        _set.Remove(entity);
    }
}
