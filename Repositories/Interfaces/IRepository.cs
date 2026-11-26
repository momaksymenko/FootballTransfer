namespace Repositories.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    Task<TEntity?> GetByIdAsync(params object[] keyValues);
    Task<List<TEntity>> GetAllAsync(bool asNoTracking = true);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
