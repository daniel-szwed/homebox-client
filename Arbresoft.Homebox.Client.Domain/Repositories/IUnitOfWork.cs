namespace Arbresoft.Homebox.Client.Domain.Repositories;

public interface IUnitOfWork
{
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : EntityBase;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}