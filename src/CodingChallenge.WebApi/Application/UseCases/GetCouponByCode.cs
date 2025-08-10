namespace CodingChallenge.WebApi.Application.UseCases;

using CodingChallenge.WebApi.Application.Ports;
using CodingChallenge.WebApi.Models;

public sealed class GetCouponByCode(ICouponRepository repo)
{
    public Task<Coupon?> ExecuteAsync(string couponCode, CancellationToken ct)
    {
        return repo.GetByCodeAsync(couponCode, ct);
    }
}