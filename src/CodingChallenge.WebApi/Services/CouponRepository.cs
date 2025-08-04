using System.Collections.Concurrent;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class CouponRepository : ICouponRepository
{
    private readonly ConcurrentDictionary<Guid, Coupon> _couponsById;
    private readonly ConcurrentDictionary<string, Guid> _couponsByCode;
    private readonly ConcurrentDictionary<Guid, object> _usageLocks;
    private readonly object _lockObject = new();

    public CouponRepository()
    {
        _couponsById = new ConcurrentDictionary<Guid, Coupon>();
        _couponsByCode = new ConcurrentDictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        _usageLocks = new ConcurrentDictionary<Guid, object>();
    }

    public async Task<Coupon?> GetByIdAsync(Guid id)
    {
        await Task.CompletedTask; // Make it truly async for future database integration
        return _couponsById.TryGetValue(id, out var coupon) ? coupon : null;
    }

    public async Task<Coupon?> GetByCouponCodeAsync(string couponCode)
    {
        await Task.CompletedTask;

        if (string.IsNullOrWhiteSpace(couponCode))
            return null;

        if (_couponsByCode.TryGetValue(couponCode, out var id))
        {
            return await GetByIdAsync(id);
        }

        return null;
    }

    public async Task<IEnumerable<Coupon>> GetAllAsync()
    {
        await Task.CompletedTask;
        return _couponsById.Values.ToList();
    }

    public async Task<bool> CreateAsync(Coupon coupon)
    {
        await Task.CompletedTask;

        if (coupon == null)
            return false;

        // Check if coupon code already exists (case-insensitive)
        if (_couponsByCode.ContainsKey(coupon.CouponCode))
            return false;

        // Add coupon and create usage lock
        var added = _couponsById.TryAdd(coupon.Id, coupon);
        if (added)
        {
            _couponsByCode.TryAdd(coupon.CouponCode, coupon.Id);
            _usageLocks.TryAdd(coupon.Id, new object());
        }

        return added;
    }

    public async Task<bool> UpdateAsync(Coupon coupon)
    {
        await Task.CompletedTask;

        if (coupon == null)
            return false;

        // Check if coupon exists
        if (!_couponsById.ContainsKey(coupon.Id))
            return false;

        // Get existing coupon to check if coupon code changed
        var existing = _couponsById[coupon.Id];

        // If coupon code changed, check if new code is available
        if (!string.Equals(existing.CouponCode, coupon.CouponCode, StringComparison.OrdinalIgnoreCase))
        {
            if (_couponsByCode.ContainsKey(coupon.CouponCode))
                return false; // New coupon code already exists

            // Remove old coupon code mapping and add new one
            _couponsByCode.TryRemove(existing.CouponCode, out _);
            _couponsByCode.TryAdd(coupon.CouponCode, coupon.Id);
        }

        // Update the coupon
        _couponsById[coupon.Id] = coupon;
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await Task.CompletedTask;

        if (_couponsById.TryRemove(id, out var coupon))
        {
            _couponsByCode.TryRemove(coupon.CouponCode, out _);
            _usageLocks.TryRemove(id, out _);
            return true;
        }

        return false;
    }

    public async Task<bool> IncrementUsageAsync(Guid id)
    {
        await Task.CompletedTask;

        if (!_couponsById.TryGetValue(id, out var coupon))
            return false;

        // Get or create usage lock for this specific coupon
        var usageLock = _usageLocks.GetOrAdd(id, _ => new object());

        lock (usageLock)
        {
            // Re-fetch coupon to ensure we have latest version
            if (!_couponsById.TryGetValue(id, out coupon))
                return false;

            // Check if usage can be incremented
            if (coupon.MaxUsages > 0 && coupon.Usages >= coupon.MaxUsages)
                return false;

            // Create updated coupon with incremented usage
            var updatedCoupon = coupon with { Usages = coupon.Usages + 1 };
            _couponsById[id] = updatedCoupon;

            return true;
        }
    }

    public async Task<bool> DecrementUsageAsync(Guid id)
    {
        await Task.CompletedTask;

        if (!_couponsById.TryGetValue(id, out var coupon))
            return false;

        var usageLock = _usageLocks.GetOrAdd(id, _ => new object());

        lock (usageLock)
        {
            // Re-fetch coupon to ensure we have latest version
            if (!_couponsById.TryGetValue(id, out coupon))
                return false;

            // Check if usage can be decremented
            if (coupon.Usages <= 0)
                return false;

            // Create updated coupon with decremented usage
            var updatedCoupon = coupon with { Usages = coupon.Usages - 1 };
            _couponsById[id] = updatedCoupon;

            return true;
        }
    }

    public async Task<bool> CanUseAsync(Guid id)
    {
        await Task.CompletedTask;

        if (!_couponsById.TryGetValue(id, out var coupon))
            return false;

        // MaxUsages = 0 means unlimited usage
        return coupon.MaxUsages == 0 || coupon.Usages < coupon.MaxUsages;
    }

    public async Task<bool> ExistsAsync(string couponCode)
    {
        await Task.CompletedTask;

        if (string.IsNullOrWhiteSpace(couponCode))
            return false;

        return _couponsByCode.ContainsKey(couponCode);
    }

    public async Task<int> GetUsageCountAsync(Guid id)
    {
        await Task.CompletedTask;

        if (_couponsById.TryGetValue(id, out var coupon))
            return coupon.Usages;

        return -1; // Coupon not found
    }
}
