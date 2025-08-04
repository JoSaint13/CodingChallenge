using CodingChallenge.WebApi.Domain.Interfaces;
using CodingChallenge.WebApi.Infrastructure.Repositories;

namespace CodingChallenge.WebApi.Infrastructure.Persistence;

public class InMemoryUnitOfWork : IUnitOfWork
{
    private readonly InMemoryDataStore _dataStore;
    private bool _disposed;

    public InMemoryUnitOfWork(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        Coupons = new CouponRepository(_dataStore);
    }

    public ICouponRepository Coupons { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}