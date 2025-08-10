namespace CodingChallenge.WebApi.Application.Ports;

using CodingChallenge.WebApi.Models;

public interface ICouponRepository
{
    Task<Coupon?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Coupon?> GetByCodeAsync(string couponCode, CancellationToken ct);
    Task UpsertAsync(Coupon coupon, CancellationToken ct);
}