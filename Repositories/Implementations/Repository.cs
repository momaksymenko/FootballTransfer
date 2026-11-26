using Data.Context;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    protected readonly FootballTransferDbContext Context;
    protected readonly DbSet<TEntity> Entities;

    public Repository(FootballTransferDbContext context)
    {
        Context = context;
        Entities = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(params object[] keyValues)
    {
        return await Entities.FindAsync(keyValues);
    }

    public async Task<List<TEntity>> GetAllAsync(bool asNoTracking = true)
    {
        IQueryable<TEntity> query = Entities;

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return await query.ToListAsync();
    }

    public async Task AddAsync(TEntity entity)
    {
        await Entities.AddAsync(entity);
    }

    public void Update(TEntity entity)
    {
        Entities.Update(entity);
    }

    public void Remove(TEntity entity)
    {
        Entities.Remove(entity);
    }
}
