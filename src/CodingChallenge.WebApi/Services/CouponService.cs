using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class CouponService(ICouponRepository repository) : ICouponService
{
    public async Task<ServiceResult<Coupon>> GetByIdAsync(Guid id)
    {
        var coupon = await repository.GetByIdAsync(id);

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

        var coupon = await repository.GetByCouponCodeAsync(couponCode);

        if (coupon == null)
        {
            return ServiceResult<Coupon>.ErrorResult($"Coupon with code '{couponCode}' not found", 404);
        }

        return ServiceResult<Coupon>.SuccessResult(coupon);
    }

    public async Task<ServiceResult<IEnumerable<Coupon>>> GetAllAsync()
    {
        var coupons = await repository.GetAllAsync();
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
        var existingCoupon = await repository.GetByIdAsync(id);

        if (existingCoupon == null)
        {
            // Create new coupon
            var created = await repository.CreateAsync(coupon);
            if (!created)
            {
                return ServiceResult<Coupon>.ErrorResult($"Coupon code '{coupon.CouponCode}' already exists", 409);
            }

            return ServiceResult<Coupon>.SuccessResult(coupon, 201);
        }
        else
        {
            // Update existing coupon
            var updated = await repository.UpdateAsync(coupon);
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
        var canUse = await repository.CanUseAsync(id);
        if (!canUse)
        {
            var coupon = await repository.GetByIdAsync(id);
            if (coupon == null)
            {
                return ServiceResult<bool>.ErrorResult($"Coupon with ID {id} not found", 404);
            }

            return ServiceResult<bool>.ErrorResult("Coupon usage limit exceeded", 400);
        }

        // Increment usage
        var success = await repository.IncrementUsageAsync(id);
        if (!success)
        {
            return ServiceResult<bool>.ErrorResult("Failed to update coupon usage", 400);
        }

        return ServiceResult<bool>.SuccessResult(true);
    }

    public async Task<ServiceResult<bool>> ValidateUsageAsync(Guid id)
    {
        var canUse = await repository.CanUseAsync(id);

        if (!canUse)
        {
            var coupon = await repository.GetByIdAsync(id);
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
        // Modern pattern matching with guard clauses
        return coupon switch
        {
            null => ServiceResult<Coupon>.ErrorResult("Coupon cannot be null", 400),
            { CouponCode: null or "" } => ServiceResult<Coupon>.ErrorResult("Coupon code cannot be empty", 400),
            { Name: null or "" } => ServiceResult<Coupon>.ErrorResult("Coupon name cannot be empty", 400),
            { Price: < 0 } => ServiceResult<Coupon>.ErrorResult("Price cannot be negative", 400),
            { MaxUsages: < 0 } => ServiceResult<Coupon>.ErrorResult("MaxUsages cannot be negative", 400),
            { Usages: < 0 } => ServiceResult<Coupon>.ErrorResult("Usages cannot be negative", 400),
            { MaxUsages: > 0 } when coupon.Usages > coupon.MaxUsages =>
                ServiceResult<Coupon>.ErrorResult("Usages cannot exceed MaxUsages", 400),
            { ProductCodes: null or { Length: 0 } } =>
                ServiceResult<Coupon>.ErrorResult("At least one product code is required", 400),
            _ => ValidateProductCodes(coupon)
        };
    }

    private static ServiceResult<Coupon> ValidateProductCodes(Coupon coupon)
    {

        // Check for duplicate product codes using modern LINQ
        if (coupon.ProductCodes.Any(string.IsNullOrWhiteSpace))
        {
            return ServiceResult<Coupon>.ErrorResult("Product codes cannot be empty", 400);
        }

        var duplicateCode = coupon.ProductCodes
            .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .FirstOrDefault();

        if (duplicateCode is not null)
        {
            return ServiceResult<Coupon>.ErrorResult($"Duplicate product code: {duplicateCode}", 400);
        }

        return ServiceResult<Coupon>.SuccessResult(coupon);
    }
}
