using Microsoft.EntityFrameworkCore;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Data;

namespace CodingChallenge.WebApi.Services;

/// <summary>
/// Entity Framework-based repository with optimistic concurrency support
/// </summary>
public class CouponRepository(CouponDbContext context) : ICouponRepository
{
    public async Task<Coupon?> GetByIdAsync(Guid id)
    {
        var entity = await context.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return entity?.ToCoupon();
    }

    public async Task<Coupon?> GetByCouponCodeAsync(string couponCode)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return null;

        var entity = await context.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => EF.Functions.Like(c.CouponCode.ToLower(), couponCode.ToLower()));

        return entity?.ToCoupon();
    }

    public async Task<IEnumerable<Coupon>> GetAllAsync()
    {
        var entities = await context.Coupons
            .AsNoTracking()
            .ToListAsync();

        return entities.Select(e => e.ToCoupon());
    }

    public async Task<bool> CreateAsync(Coupon coupon)
    {
        if (coupon == null)
            return false;

        try
        {
            // Check if coupon code already exists (case-insensitive)
            var existingByCode = await context.Coupons
                .AsNoTracking()
                .AnyAsync(c => EF.Functions.Like(c.CouponCode.ToLower(), coupon.CouponCode.ToLower()));

            if (existingByCode)
                return false;

            var entity = CouponEntity.FromCoupon(coupon);
            context.Coupons.Add(entity);

            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint") == true)
        {
            // Handle unique constraint violation (race condition)
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Coupon coupon)
    {
        if (coupon == null)
            return false;

        try
        {
            var entity = await context.Coupons
                .FirstOrDefaultAsync(c => c.Id == coupon.Id);

            if (entity == null)
                return false;

            // Check if coupon code is being changed and if new code already exists
            if (!string.Equals(entity.CouponCode, coupon.CouponCode, StringComparison.OrdinalIgnoreCase))
            {
                var codeExists = await context.Coupons
                    .AsNoTracking()
                    .AnyAsync(c => c.Id != coupon.Id &&
                                 EF.Functions.Like(c.CouponCode.ToLower(), coupon.CouponCode.ToLower()));

                if (codeExists)
                    return false;
            }

            entity.UpdateFromCoupon(coupon);

            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Handle optimistic concurrency conflict
            return false;
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint") == true)
        {
            // Handle unique constraint violation
            return false;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            var entity = await context.Coupons
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                return false;

            context.Coupons.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Handle optimistic concurrency conflict
            return false;
        }
    }

    public async Task<bool> IncrementUsageAsync(Guid id)
    {
        const int maxRetries = 3;
        var retryCount = 0;

        while (retryCount < maxRetries)
        {
            try
            {
                var entity = await context.Coupons
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                    return false;

                // Check if usage can be incremented
                if (entity.MaxUsages > 0 && entity.Usages >= entity.MaxUsages)
                    return false;

                entity.Usages++;

                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Optimistic concurrency conflict - refresh and retry
                retryCount++;
                context.ChangeTracker.Clear(); // Clear tracked entities

                if (retryCount >= maxRetries)
                    return false;

                // Small delay before retry
                await Task.Delay(10 * retryCount);
            }
        }

        return false;
    }

    public async Task<bool> DecrementUsageAsync(Guid id)
    {
        const int maxRetries = 3;
        var retryCount = 0;

        while (retryCount < maxRetries)
        {
            try
            {
                var entity = await context.Coupons
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                    return false;

                // Check if usage can be decremented
                if (entity.Usages <= 0)
                    return false;

                entity.Usages--;

                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Optimistic concurrency conflict - refresh and retry
                retryCount++;
                context.ChangeTracker.Clear(); // Clear tracked entities

                if (retryCount >= maxRetries)
                    return false;

                // Small delay before retry
                await Task.Delay(10 * retryCount);
            }
        }

        return false;
    }

    public async Task<bool> CanUseAsync(Guid id)
    {
        var entity = await context.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (entity == null)
            return false;

        // MaxUsages = 0 means unlimited usage
        return entity.MaxUsages == 0 || entity.Usages < entity.MaxUsages;
    }

    public async Task<bool> ExistsAsync(string couponCode)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return false;

        return await context.Coupons
            .AsNoTracking()
            .AnyAsync(c => EF.Functions.Like(c.CouponCode.ToLower(), couponCode.ToLower()));
    }

    public async Task<int> GetUsageCountAsync(Guid id)
    {
        var entity = await context.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return entity?.Usages ?? -1; // -1 indicates coupon not found
    }
}
