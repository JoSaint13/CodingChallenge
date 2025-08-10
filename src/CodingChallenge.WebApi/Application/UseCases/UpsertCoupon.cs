namespace CodingChallenge.WebApi.Application.UseCases;

using CodingChallenge.WebApi.Application.Ports;
using CodingChallenge.WebApi.Models;

public sealed class UpsertCoupon(ICouponRepository repo)
{
    public enum Result { Ok, Created, Conflict }

    public async Task<Result> ExecuteAsync(Coupon request, CancellationToken ct)
    {
        var existing = await repo.GetByIdAsync(request.Id, ct);
        if (existing is not null)
        {
            // Enforce immutability of CouponCode
            if (!string.Equals(existing.CouponCode, request.CouponCode, StringComparison.OrdinalIgnoreCase))
            {
                return Result.Conflict;
            }
            // Validate usages change rule universally: if changed, delta must be ±1
            var delta = request.Usages - existing.Usages;
            if (delta != 0 && delta is < -1 or > 1)
            {
                return Result.Conflict;
            }

            // Bounds checks
            if (request.Usages < 0)
            {
                return Result.Conflict;
            }
            if (existing.MaxUsages != 0 && request.Usages > existing.MaxUsages)
            {
                return Result.Conflict;
            }
            await repo.UpsertAsync(request with { CouponCode = existing.CouponCode }, ct);
            return Result.Ok;
        }
        else
        {
            // New coupon: ensure code uniqueness
            var byCode = await repo.GetByCodeAsync(request.CouponCode, ct);
            if (byCode is not null)
            {
                return Result.Conflict;
            }
            // Initial usages validation when creating
            if (request.Usages < 0)
            {
                return Result.Conflict;
            }
            if (request.MaxUsages != 0 && request.Usages > request.MaxUsages)
            {
                return Result.Conflict;
            }
            await repo.UpsertAsync(request, ct);
            return Result.Created;
        }
    }
}