using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public interface ICouponService
{
    Task<ServiceResult<Coupon>> GetByIdAsync(Guid id);
    Task<ServiceResult<Coupon>> GetByCouponCodeAsync(string couponCode);
    Task<ServiceResult<IEnumerable<Coupon>>> GetAllAsync();
    Task<ServiceResult<Coupon>> CreateOrUpdateAsync(Guid id, Coupon coupon);
    Task<ServiceResult<bool>> UseCouponAsync(Guid id);
    Task<ServiceResult<bool>> ValidateUsageAsync(Guid id);
}

public record ServiceResult<T>(bool Success, T? Data, string? ErrorMessage, int StatusCode)
{
    public static ServiceResult<T> SuccessResult(T data, int statusCode = 200)
    {
        return new(true, data, null, statusCode);
    }

    public static ServiceResult<T> ErrorResult(string errorMessage, int statusCode = 400)
    {
        return new(false, default, errorMessage, statusCode);
    }

    // Modern pattern matching for result handling
    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<string, int, TResult> onError)
    {
        return Success switch
        {
            true when Data is not null => onSuccess(Data),
            _ => onError(ErrorMessage ?? "Unknown error", StatusCode)
        };
    }

    // Implicit conversion to bool for easier checking
    public static implicit operator bool(ServiceResult<T> result)
    {
        return result.Success;
    }
}
