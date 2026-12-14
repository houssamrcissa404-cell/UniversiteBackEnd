using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public abstract class Repository<T>(UniversiteDbContext context) : IRepository<T> where T : class
{
    protected UniversiteDbContext Context { get; } = context;
    protected DbSet<T> Set => Context.Set<T>();
    protected virtual IQueryable<T> Query => Set;

    public async Task<T> CreateAsync(T entity)
    {
        var entry = Set.Add(entity);
        await SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(T entity)
    {
        Set.Update(entity);
        await SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(long id)
    {
        var entity = await FindAsync(id);
        if (entity is not null)
            await DeleteAsync(entity);
    }

    public async Task DeleteAsync(T entity)
    {
        Set.Remove(entity);
        await SaveChangesAsync();
    }

    public virtual async Task<T?> FindAsync(long id) => await Set.FindAsync(id);

    public virtual async Task<T?> FindAsync(params object[] keyValues) =>
        await Set.FindAsync(keyValues);

    public Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> condition) =>
        Query.Where(condition).ToListAsync();

    public Task<List<T>> FindAllAsync() => Query.ToListAsync();

    public Task SaveChangesAsync() => Context.SaveChangesAsync();
}
