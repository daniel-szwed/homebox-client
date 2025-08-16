using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Repositories;

namespace Arbresoft.Homebox.Client.Infrastructure.Repositories;
public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        return new Transaction(transaction);
    }

    public IRepository<TEntity> GetRepository<TEntity>() where TEntity : EntityBase
    {
        var repositoryType = typeof(Repository<>).MakeGenericType(typeof(TEntity));
        var repository = Activator.CreateInstance(repositoryType, context);

        return (repository as IRepository<TEntity>)!;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}