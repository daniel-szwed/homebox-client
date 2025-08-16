using Arbresoft.Homebox.Client.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Arbresoft.Homebox.Client.Infrastructure.Repositories;

public sealed class Transaction(IDbContextTransaction transaction) : ITransaction
{
    public Task CommitAsync(CancellationToken cancellationToken = default)
    {
        return transaction.CommitAsync(cancellationToken);
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        return transaction.RollbackAsync(cancellationToken);
    }

    public void Dispose()
    {
        transaction.Dispose();
    }
}