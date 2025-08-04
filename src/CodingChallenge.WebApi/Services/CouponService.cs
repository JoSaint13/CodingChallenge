using CodingChallenge.WebApi.Domain.Entities;
using CodingChallenge.WebApi.Domain.Interfaces;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class CouponService : ICouponService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDistributedLockService _lockService;
    private readonly ILogger<CouponService> _logger;
    private const int LockTimeoutSeconds = 30;

    public CouponService(
        IUnitOfWork unitOfWork,
        IDistributedLockService lockService,
        ILogger<CouponService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _lockService = lockService ?? throw new ArgumentNullException(nameof(lockService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Coupons.GetByIdAsync(id, cancellationToken);
        return entity != null ? MapToDto(entity) : null;
    }

    public async Task<Coupon?> GetByCouponCodeAsync(string couponCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
            return null;

        var entity = await _unitOfWork.Coupons.GetByCouponCodeAsync(couponCode, cancellationToken);
        return entity != null ? MapToDto(entity) : null;
    }

    public async Task<Coupon> CreateOrUpdateAsync(Guid id, Coupon coupon, CancellationToken cancellationToken = default)
    {
        if (coupon == null)
            throw new ArgumentNullException(nameof(coupon));

        var lockKey = $"coupon:{id}";
        await using var distributedLock = await _lockService.AcquireLockAsync(
            lockKey, 
            TimeSpan.FromSeconds(LockTimeoutSeconds), 
            cancellationToken);
        
        if (distributedLock == null || !distributedLock.IsAcquired)
        {
            throw new InvalidOperationException($"Could not acquire lock for coupon {id}");
        }

        var existingEntity = await _unitOfWork.Coupons.GetByIdAsync(id, cancellationToken);
        
        if (existingEntity != null)
        {
            if (!string.Equals(existingEntity.CouponCode, coupon.CouponCode, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Cannot change coupon code once created");
            }

            existingEntity.Update(
                coupon.Name,
                coupon.Description,
                coupon.Price,
                coupon.MaxUsages,
                coupon.ProductCodes);
            
            await _unitOfWork.Coupons.UpdateAsync(existingEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Updated coupon {CouponId} with code {CouponCode}", id, existingEntity.CouponCode);
            return MapToDto(existingEntity);
        }
        else
        {
            var existingWithCode = await _unitOfWork.Coupons.GetByCouponCodeAsync(coupon.CouponCode, cancellationToken);
            if (existingWithCode != null)
            {
                throw new InvalidOperationException($"Coupon with code {coupon.CouponCode} already exists");
            }

            var newEntity = new CouponEntity(
                id,
                coupon.Name,
                coupon.Description,
                coupon.CouponCode,
                coupon.Price,
                coupon.MaxUsages,
                coupon.Usages,
                coupon.ProductCodes);
            
            await _unitOfWork.Coupons.CreateAsync(newEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Created new coupon {CouponId} with code {CouponCode}", id, newEntity.CouponCode);
            return MapToDto(newEntity);
        }
    }

    public async Task<Coupon> IncrementUsageAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var lockKey = $"coupon:{id}";
        await using var distributedLock = await _lockService.AcquireLockAsync(
            lockKey, 
            TimeSpan.FromSeconds(LockTimeoutSeconds), 
            cancellationToken);
        
        if (distributedLock == null || !distributedLock.IsAcquired)
        {
            throw new InvalidOperationException($"Could not acquire lock for coupon {id}");
        }

        var entity = await _unitOfWork.Coupons.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"Coupon with ID {id} not found");
        }

        entity.IncrementUsage();
        await _unitOfWork.Coupons.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Incremented usage for coupon {CouponId} to {UsageCount}", id, entity.Usages);
        return MapToDto(entity);
    }

    public async Task<Coupon> DecrementUsageAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var lockKey = $"coupon:{id}";
        await using var distributedLock = await _lockService.AcquireLockAsync(
            lockKey, 
            TimeSpan.FromSeconds(LockTimeoutSeconds), 
            cancellationToken);
        
        if (distributedLock == null || !distributedLock.IsAcquired)
        {
            throw new InvalidOperationException($"Could not acquire lock for coupon {id}");
        }

        var entity = await _unitOfWork.Coupons.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"Coupon with ID {id} not found");
        }

        entity.DecrementUsage();
        await _unitOfWork.Coupons.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Decremented usage for coupon {CouponId} to {UsageCount}", id, entity.Usages);
        return MapToDto(entity);
    }

    private static Coupon MapToDto(CouponEntity entity)
    {
        return new Coupon(
            entity.Id,
            entity.Name,
            entity.Description,
            entity.CouponCode,
            entity.Price,
            entity.MaxUsages,
            entity.Usages,
            entity.ProductCodes.ToArray());
    }
}