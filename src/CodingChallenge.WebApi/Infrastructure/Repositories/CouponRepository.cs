using CodingChallenge.WebApi.Domain.Entities;
using CodingChallenge.WebApi.Domain.Interfaces;
using CodingChallenge.WebApi.Infrastructure.Persistence;

namespace CodingChallenge.WebApi.Infrastructure.Repositories;

public class CouponRepository : ICouponRepository
{
    private readonly InMemoryDataStore _dataStore;

    public CouponRepository(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
    }

    public async Task<CouponEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dataStore.GetByIdAsync(id);
    }

    public async Task<CouponEntity?> GetByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return null;
            
        return await _dataStore.GetByCouponCodeAsync(couponCode);
    }

    public async Task<IEnumerable<CouponEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dataStore.GetAllAsync();
    }

    public async Task CreateAsync(CouponEntity coupon, CancellationToken cancellationToken = default)
    {
        if (coupon == null)
            throw new ArgumentNullException(nameof(coupon));
            
        await _dataStore.AddAsync(coupon);
    }

    public async Task UpdateAsync(CouponEntity coupon, CancellationToken cancellationToken = default)
    {
        if (coupon == null)
            throw new ArgumentNullException(nameof(coupon));
            
        await _dataStore.UpdateAsync(coupon);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dataStore.ExistsAsync(id);
    }

    public async Task<bool> ExistsByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return false;
            
        return await _dataStore.ExistsByCouponCodeAsync(couponCode);
    }
}