using CodingChallenge.WebApi.Application.Ports;
using CodingChallenge.WebApi.Application.UseCases;
using CodingChallenge.WebApi.Models;
using NSubstitute;
using Shouldly;

namespace CodingChallenge.WebApi.Tests.Unit;

public class UpsertCouponTests
{
    private static Coupon Make(Guid? id = null, string? code = null, int usages = 0, int max = 0)
    {
        return CouponTestFactory.Create(id, code ?? "CODE", usages, max);
    }

    [Fact]
    public async Task Update_Rejects_CodeChange()
    {
        var repository = Substitute.For<ICouponRepository>();
        var couponId = Guid.NewGuid();
        repository.GetByIdAsync(couponId, Arg.Any<CancellationToken>()).Returns(Make(couponId, "AAA"));
        var useCase = new UpsertCoupon(repository);

        var result = await useCase.ExecuteAsync(Make(couponId, "BBB"), CancellationToken.None);

        result.ShouldBe(UpsertCoupon.Result.Conflict);
    }

    [Fact]
    public async Task Update_Rejects_UsagesDeltaGreaterThanOne()
    {
        var repository = Substitute.For<ICouponRepository>();
        var couponId = Guid.NewGuid();
        repository.GetByIdAsync(couponId, Arg.Any<CancellationToken>()).Returns(Make(couponId, usages: 1, max: 5));
        var useCase = new UpsertCoupon(repository);

        var result = await useCase.ExecuteAsync(Make(couponId, usages: 3, max: 5), CancellationToken.None);

        result.ShouldBe(UpsertCoupon.Result.Conflict);
    }

    [Theory]
    [InlineData(0, 0, UpsertCoupon.Result.Ok)] // no change
    [InlineData(1, 2, UpsertCoupon.Result.Ok)] // +1
    [InlineData(2, 1, UpsertCoupon.Result.Ok)] // -1
    [InlineData(0, -1, UpsertCoupon.Result.Conflict)] // negative
    [InlineData(1, 3, UpsertCoupon.Result.Conflict)] // +2
    public async Task Update_UsagesDelta_Rules_Are_Enforced(int current, int next, UpsertCoupon.Result expected)
    {
        var repository = Substitute.For<ICouponRepository>();
        var couponId = Guid.NewGuid();
        repository.GetByIdAsync(couponId, Arg.Any<CancellationToken>()).Returns(Make(couponId, usages: current, max: 0)); // unlimited
        var useCase = new UpsertCoupon(repository);

        var result = await useCase.ExecuteAsync(Make(couponId, usages: next, max: 0), CancellationToken.None);

        result.ShouldBe(expected);
    }

    [Fact]
    public async Task Create_Rejects_UsagesOverMax()
    {
        var repository = Substitute.For<ICouponRepository>();
        var coupon = Make(usages: 2, max: 1);
        repository.GetByIdAsync(coupon.Id, Arg.Any<CancellationToken>()).Returns((Coupon?)null);
        repository.GetByCodeAsync(coupon.CouponCode, Arg.Any<CancellationToken>()).Returns((Coupon?)null);
        var useCase = new UpsertCoupon(repository);

        var result = await useCase.ExecuteAsync(coupon, CancellationToken.None);

        result.ShouldBe(UpsertCoupon.Result.Conflict);
    }
}