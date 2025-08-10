namespace CodingChallenge.WebApi.Application.UseCases;

using CodingChallenge.WebApi.Application.Ports;
using CodingChallenge.WebApi.Models;

public sealed class GetCouponById(ICouponRepository repo)
{
    public Task<Coupon?> ExecuteAsync(Guid id, CancellationToken ct)
    {
        return repo.GetByIdAsync(id, ct);
    }
}