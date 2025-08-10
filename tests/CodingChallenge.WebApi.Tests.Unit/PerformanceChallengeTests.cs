using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using NSubstitute;
using Shouldly;

namespace CodingChallenge.WebApi.Tests.Unit;

public class PerformanceChallengeTests
{
    [Fact]
    public void CountCouponsWithUniqueProductCodes_ReturnsZero_WhenNoCoupons()
    {
        var repository = Substitute.For<IPerformanceChallengeRepository>();
        repository.GetAll().Returns(Array.Empty<Coupon>());
        var challenge = new PerformanceChallenge(repository);

        var result = challenge.CountCouponsWithUniqueProductCodes();

        result.ShouldBe(0);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_CountsCaseInsensitiveUniqueness()
    {
        var coupons = new[]
        {
            CouponTestFactory.Create(code: "CODE1", productCodes: ["PC1","pc2"]),
            CouponTestFactory.Create(code: "CODE2", productCodes: ["PC2","PC3"]),
            CouponTestFactory.Create(code: "CODE3", productCodes: ["PC3"]),
        };

        var repository = Substitute.For<IPerformanceChallengeRepository>();
        repository.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(repository);

        // Unique codes: PC1 appears once; PC2 appears in 2 coupons; PC3 appears in 2 coupons
        // Only first coupon has a unique code
        var result = challenge.CountCouponsWithUniqueProductCodes();

        result.ShouldBe(1);
    }

    [Theory]
    [MemberData(nameof(AllSharedCases))]
    public void CountCouponsWithUniqueProductCodes_AllShared_ReturnsZero(Coupon[] coupons)
    {
        var repository = Substitute.For<IPerformanceChallengeRepository>();
        repository.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(repository);

        var result = challenge.CountCouponsWithUniqueProductCodes();
        result.ShouldBe(0);
    }

    public static IEnumerable<object[]> AllSharedCases()
    {
        yield return new object[]
        {
            new[]
            {
                CouponTestFactory.Create(code: "C1", productCodes: ["X","Y"]),
                CouponTestFactory.Create(code: "C2", productCodes: ["x","y"]),
            }
        };
        yield return new object[]
        {
            new[]
            {
                CouponTestFactory.Create(code: "C1", productCodes: ["A"]),
                CouponTestFactory.Create(code: "C2", productCodes: ["a"]),
                CouponTestFactory.Create(code: "C3", productCodes: ["A"]),
            }
        };
    }
}