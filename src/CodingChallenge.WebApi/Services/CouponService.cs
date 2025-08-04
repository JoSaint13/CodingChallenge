using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class CouponService : ICouponService
{
    private readonly ICouponRepository _repository;

    public CouponService(ICouponRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<Coupon>> GetByIdAsync(Guid id)
    {
        var coupon = await _repository.GetByIdAsync(id);

        if (coupon == null)
        {
            return ServiceResult<Coupon>.ErrorResult($"Coupon with ID {id} not found", 404);
        }

        return ServiceResult<Coupon>.SuccessResult(coupon);
    }

    public async Task<ServiceResult<Coupon>> GetByCouponCodeAsync(string couponCode)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
        {
            return ServiceResult<Coupon>.ErrorResult("Coupon code cannot be empty", 400);
        }

        var coupon = await _repository.GetByCouponCodeAsync(couponCode);

        if (coupon == null)
        {
            return ServiceResult<Coupon>.ErrorResult($"Coupon with code '{couponCode}' not found", 404);
        }

        return ServiceResult<Coupon>.SuccessResult(coupon);
    }

    public async Task<ServiceResult<IEnumerable<Coupon>>> GetAllAsync()
    {
        var coupons = await _repository.GetAllAsync();
        return ServiceResult<IEnumerable<Coupon>>.SuccessResult(coupons);
    }

    public async Task<ServiceResult<Coupon>> CreateOrUpdateAsync(Guid id, Coupon coupon)
    {
        // Validate input
        var validationResult = ValidateCoupon(coupon);
        if (!validationResult.Success)
        {
            return ServiceResult<Coupon>.ErrorResult(validationResult.ErrorMessage!, validationResult.StatusCode);
        }

        // Ensure the coupon ID matches the route parameter
        if (coupon.Id != id)
        {
            coupon = coupon with { Id = id };
        }

        // Check if coupon exists
        var existingCoupon = await _repository.GetByIdAsync(id);

        if (existingCoupon == null)
        {
            // Create new coupon
            var created = await _repository.CreateAsync(coupon);
            if (!created)
            {
                return ServiceResult<Coupon>.ErrorResult($"Coupon code '{coupon.CouponCode}' already exists", 409);
            }

            return ServiceResult<Coupon>.SuccessResult(coupon, 201);
        }
        else
        {
            // Update existing coupon
            var updated = await _repository.UpdateAsync(coupon);
            if (!updated)
            {
                return ServiceResult<Coupon>.ErrorResult($"Coupon code '{coupon.CouponCode}' already exists", 409);
            }

            return ServiceResult<Coupon>.SuccessResult(coupon, 200);
        }
    }

    public async Task<ServiceResult<bool>> UseCouponAsync(Guid id)
    {
        // Check if coupon can be used
        var canUse = await _repository.CanUseAsync(id);
        if (!canUse)
        {
            var coupon = await _repository.GetByIdAsync(id);
            if (coupon == null)
            {
                return ServiceResult<bool>.ErrorResult($"Coupon with ID {id} not found", 404);
            }

            return ServiceResult<bool>.ErrorResult("Coupon usage limit exceeded", 400);
        }

        // Increment usage
        var success = await _repository.IncrementUsageAsync(id);
        if (!success)
        {
            return ServiceResult<bool>.ErrorResult("Failed to update coupon usage", 400);
        }

        return ServiceResult<bool>.SuccessResult(true);
    }

    public async Task<ServiceResult<bool>> ValidateUsageAsync(Guid id)
    {
        var canUse = await _repository.CanUseAsync(id);

        if (!canUse)
        {
            var coupon = await _repository.GetByIdAsync(id);
            if (coupon == null)
            {
                return ServiceResult<bool>.ErrorResult($"Coupon with ID {id} not found", 404);
            }

            return ServiceResult<bool>.ErrorResult("Coupon usage limit exceeded", 400);
        }

        return ServiceResult<bool>.SuccessResult(true);
    }

    private static ServiceResult<Coupon> ValidateCoupon(Coupon coupon)
    {
        if (coupon == null)
        {
            return ServiceResult<Coupon>.ErrorResult("Coupon cannot be null", 400);
        }

        if (string.IsNullOrWhiteSpace(coupon.CouponCode))
        {
            return ServiceResult<Coupon>.ErrorResult("Coupon code cannot be empty", 400);
        }

        if (string.IsNullOrWhiteSpace(coupon.Name))
        {
            return ServiceResult<Coupon>.ErrorResult("Coupon name cannot be empty", 400);
        }

        if (coupon.Price < 0)
        {
            return ServiceResult<Coupon>.ErrorResult("Price cannot be negative", 400);
        }

        if (coupon.MaxUsages < 0)
        {
            return ServiceResult<Coupon>.ErrorResult("MaxUsages cannot be negative", 400);
        }

        if (coupon.Usages < 0)
        {
            return ServiceResult<Coupon>.ErrorResult("Usages cannot be negative", 400);
        }

        if (coupon.MaxUsages > 0 && coupon.Usages > coupon.MaxUsages)
        {
            return ServiceResult<Coupon>.ErrorResult("Usages cannot exceed MaxUsages", 400);
        }

        if (coupon.ProductCodes == null || coupon.ProductCodes.Length == 0)
        {
            return ServiceResult<Coupon>.ErrorResult("At least one product code is required", 400);
        }

        // Check for duplicate product codes (case-insensitive)
        var uniqueProductCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var code in coupon.ProductCodes)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return ServiceResult<Coupon>.ErrorResult("Product codes cannot be empty", 400);
            }

            if (!uniqueProductCodes.Add(code))
            {
                return ServiceResult<Coupon>.ErrorResult($"Duplicate product code: {code}", 400);
            }
        }

        return ServiceResult<Coupon>.SuccessResult(coupon);
    }
}
