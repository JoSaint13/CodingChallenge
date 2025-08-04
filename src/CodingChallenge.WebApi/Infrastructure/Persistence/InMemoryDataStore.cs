using System.Collections.Concurrent;
using CodingChallenge.WebApi.Domain.Entities;

namespace CodingChallenge.WebApi.Infrastructure.Persistence;

public class InMemoryDataStore
{
    private readonly ConcurrentDictionary<Guid, CouponEntity> _coupons = new();
    private readonly ConcurrentDictionary<string, Guid> _couponCodeIndex = new(StringComparer.OrdinalIgnoreCase);
    private readonly ReaderWriterLockSlim _rwLock = new();

    public async Task<CouponEntity?> GetByIdAsync(Guid id)
    {
        await Task.CompletedTask;
        _rwLock.EnterReadLock();
        try
        {
            return _coupons.TryGetValue(id, out var coupon) ? coupon : null;
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public async Task<CouponEntity?> GetByCouponCodeAsync(string couponCode)
    {
        await Task.CompletedTask;
        _rwLock.EnterReadLock();
        try
        {
            if (_couponCodeIndex.TryGetValue(couponCode, out var id))
            {
                return _coupons.TryGetValue(id, out var coupon) ? coupon : null;
            }
            return null;
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public async Task<IEnumerable<CouponEntity>> GetAllAsync()
    {
        await Task.CompletedTask;
        _rwLock.EnterReadLock();
        try
        {
            return _coupons.Values.ToList();
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public async Task AddAsync(CouponEntity coupon)
    {
        await Task.CompletedTask;
        _rwLock.EnterWriteLock();
        try
        {
            if (!_coupons.TryAdd(coupon.Id, coupon))
            {
                throw new InvalidOperationException($"Coupon with ID {coupon.Id} already exists");
            }
            
            if (!_couponCodeIndex.TryAdd(coupon.CouponCode, coupon.Id))
            {
                _coupons.TryRemove(coupon.Id, out _);
                throw new InvalidOperationException($"Coupon with code {coupon.CouponCode} already exists");
            }
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    public async Task UpdateAsync(CouponEntity coupon)
    {
        await Task.CompletedTask;
        _rwLock.EnterWriteLock();
        try
        {
            if (!_coupons.ContainsKey(coupon.Id))
            {
                throw new InvalidOperationException($"Coupon with ID {coupon.Id} not found");
            }
            
            _coupons[coupon.Id] = coupon;
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        await Task.CompletedTask;
        _rwLock.EnterReadLock();
        try
        {
            return _coupons.ContainsKey(id);
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public async Task<bool> ExistsByCouponCodeAsync(string couponCode)
    {
        await Task.CompletedTask;
        _rwLock.EnterReadLock();
        try
        {
            return _couponCodeIndex.ContainsKey(couponCode);
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }
}