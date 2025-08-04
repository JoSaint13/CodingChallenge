using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public interface ICouponService
{
    Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Coupon?> GetByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default);
    Task<Coupon> CreateOrUpdateAsync(Guid id, Coupon coupon, CancellationToken cancellationToken = default);
    Task<Coupon> IncrementUsageAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Coupon> DecrementUsageAsync(Guid id, CancellationToken cancellationToken = default);
}