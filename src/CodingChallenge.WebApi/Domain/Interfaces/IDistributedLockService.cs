namespace CodingChallenge.WebApi.Domain.Interfaces;

public interface IDistributedLockService
{
    Task<IDistributedLock?> AcquireLockAsync(string resourceKey, TimeSpan timeout, CancellationToken cancellationToken = default);
}

public interface IDistributedLock : IAsyncDisposable
{
    bool IsAcquired { get; }
    string ResourceKey { get; }
}