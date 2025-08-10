using CodingChallenge.WebApi.Infrastructure.Persistence;
using Shouldly;

namespace CodingChallenge.WebApi.Tests.Unit;

public class InMemoryCouponRepositoryTests
{
    [Fact]
    public async Task GetByCode_IsCaseInsensitive()
    {
        var repository = new InMemoryCouponRepository();
        var coupon = CouponTestFactory.Create(code: "abc");
        await repository.UpsertAsync(coupon, CancellationToken.None);

        (await repository.GetByCodeAsync("ABC", CancellationToken.None))!.Id.ShouldBe(coupon.Id);
    }

    [Fact]
    public async Task Upsert_MaintainsDualIndexes()
    {
        var repository = new InMemoryCouponRepository();
        var couponId = Guid.NewGuid();
        var originalCoupon = CouponTestFactory.Create(id: couponId, code: "CODE");
        await repository.UpsertAsync(originalCoupon, CancellationToken.None);

        var updatedCoupon = originalCoupon with { Usages = 1 };
        await repository.UpsertAsync(updatedCoupon, CancellationToken.None);

        (await repository.GetByIdAsync(couponId, CancellationToken.None))!.Usages.ShouldBe(1);
        (await repository.GetByCodeAsync("code", CancellationToken.None))!.Id.ShouldBe(couponId);
    }
}