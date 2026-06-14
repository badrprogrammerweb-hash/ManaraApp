using Manara.Data.Repositories.Interfaces;
using Manara.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Manara.Data.Repositories.Implementations;

public class Repository<T>(ManaraDbContext context) : IRepository<T> where T : EntityBase
{
    protected readonly DbSet<T> _set = context.Set<T>();

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _set.Where(predicate).ToListAsync();

    public async Task AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.Now;
        entity.UpdatedAt = DateTime.Now;
        await _set.AddAsync(entity);
    }

    public void Update(T entity)
    {
        entity.UpdatedAt = DateTime.Now;
        _set.Update(entity);
    }

    public void Remove(T entity) => _set.Remove(entity);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
