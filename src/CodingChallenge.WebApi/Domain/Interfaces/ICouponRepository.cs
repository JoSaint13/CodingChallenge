using CodingChallenge.WebApi.Domain.Entities;

namespace CodingChallenge.WebApi.Domain.Interfaces;

public interface ICouponRepository
{
    Task<CouponEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CouponEntity?> GetByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default);
    Task<IEnumerable<CouponEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(CouponEntity coupon, CancellationToken cancellationToken = default);
    Task UpdateAsync(CouponEntity coupon, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default);
}