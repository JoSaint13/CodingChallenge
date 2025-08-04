using System.Collections.Concurrent;
using CodingChallenge.WebApi.Domain.Interfaces;

namespace CodingChallenge.WebApi.Infrastructure.Services;

public class InMemoryDistributedLockService : IDistributedLockService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new(StringComparer.OrdinalIgnoreCase);

    public async Task<IDistributedLock?> AcquireLockAsync(string resourceKey, TimeSpan timeout, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(resourceKey))
            throw new ArgumentException("Resource key cannot be null or empty", nameof(resourceKey));

        var semaphore = _locks.GetOrAdd(resourceKey, _ => new SemaphoreSlim(1, 1));
        
        var acquired = await semaphore.WaitAsync(timeout, cancellationToken);
        
        if (acquired)
        {
            return new InMemoryDistributedLock(resourceKey, semaphore);
        }
        
        return null;
    }

    private class InMemoryDistributedLock : IDistributedLock
    {
        private readonly SemaphoreSlim _semaphore;
        private bool _disposed;

        public InMemoryDistributedLock(string resourceKey, SemaphoreSlim semaphore)
        {
            ResourceKey = resourceKey;
            _semaphore = semaphore;
            IsAcquired = true;
        }

        public bool IsAcquired { get; private set; }
        public string ResourceKey { get; }

        public ValueTask DisposeAsync()
        {
            if (!_disposed)
            {
                _semaphore.Release();
                IsAcquired = false;
                _disposed = true;
            }
            return ValueTask.CompletedTask;
        }
    }
}