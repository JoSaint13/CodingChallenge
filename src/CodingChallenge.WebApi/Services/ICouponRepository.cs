using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public interface ICouponRepository
{
    // Core CRUD operations
    Task<Coupon?> GetByIdAsync(Guid id);
    Task<Coupon?> GetByCouponCodeAsync(string couponCode);
    Task<IEnumerable<Coupon>> GetAllAsync();
    Task<bool> CreateAsync(Coupon coupon);
    Task<bool> UpdateAsync(Coupon coupon);
    Task<bool> DeleteAsync(Guid id);

    // Usage tracking operations
    Task<bool> IncrementUsageAsync(Guid id);
    Task<bool> DecrementUsageAsync(Guid id);
    Task<bool> CanUseAsync(Guid id);

    // Utility operations
    Task<bool> ExistsAsync(string couponCode);
    Task<int> GetUsageCountAsync(Guid id);
}
