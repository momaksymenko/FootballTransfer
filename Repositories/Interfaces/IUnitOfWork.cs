using Microsoft.EntityFrameworkCore.Storage;

namespace Repositories.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}
