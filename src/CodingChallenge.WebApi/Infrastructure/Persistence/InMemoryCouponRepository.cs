namespace CodingChallenge.WebApi.Infrastructure.Persistence;

using System.Collections.Concurrent;
using CodingChallenge.WebApi.Application.Ports;
using CodingChallenge.WebApi.Models;

public sealed class InMemoryCouponRepository : ICouponRepository
{
    private readonly ConcurrentDictionary<Guid, Coupon> _byId = new();
    private readonly ConcurrentDictionary<string, Guid> _byCode = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();

    private SemaphoreSlim GetLock(Guid id)
    {
        return _locks.GetOrAdd(id, static _ => new SemaphoreSlim(1, 1));
    }

    public Task<Coupon?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        _byId.TryGetValue(id, out var coupon);
        return Task.FromResult(coupon);
    }

    public Task<Coupon?> GetByCodeAsync(string couponCode, CancellationToken ct)
    {
        if (_byCode.TryGetValue(couponCode, out var id) && _byId.TryGetValue(id, out var coupon))
        {
            return Task.FromResult<Coupon?>(coupon);
        }
        return Task.FromResult<Coupon?>(null);
    }

    public async Task UpsertAsync(Coupon coupon, CancellationToken ct)
    {
        var gate = GetLock(coupon.Id);
        await gate.WaitAsync(ct);
        try
        {
            // Maintain dual index
            var exists = _byId.TryGetValue(coupon.Id, out var existing);
            if (!exists)
            {
                _byId[coupon.Id] = coupon;
                _byCode[coupon.CouponCode] = coupon.Id;
                return;
            }

            // If code changed only by casing, keep dictionary key consistent
            if (!string.Equals(existing!.CouponCode, coupon.CouponCode, StringComparison.Ordinal))
            {
                _byCode.TryRemove(existing.CouponCode, out _);
                _byCode[coupon.CouponCode] = coupon.Id;
            }
            _byId[coupon.Id] = coupon;
        }
        finally
        {
            gate.Release();
        }
    }
}