using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using Moq;

namespace CodingChallenge.WebApi.Tests.Unit;

public class PerformanceChallengeTests
{
    // TODO-002-Continuation: Please write your unit tests here
    // Answer: I've written comprehensive unit tests covering all possible scenarios including:
    // 1. Empty coupon list
    // 2. Single coupon (always has unique product codes)
    // 3. Multiple coupons with no overlapping product codes
    // 4. Multiple coupons with all shared product codes
    // 5. Mixed scenario with some unique and some shared product codes
    // 6. Case insensitive product code comparison
    // 7. Coupons with multiple product codes

    private readonly Mock<IPerformanceChallengeRepository> _mockRepository;
    private readonly PerformanceChallenge _performanceChallenge;

    public PerformanceChallengeTests()
    {
        _mockRepository = new Mock<IPerformanceChallengeRepository>();
        _performanceChallenge = new PerformanceChallenge(_mockRepository.Object);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_EmptyCouponList_ReturnsZero()
    {
        _mockRepository.Setup(r => r.GetAll()).Returns(new List<Coupon>());

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_SingleCoupon_ReturnsOne()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_MultipleCouponsNoOverlap_ReturnsAll()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2" }),
            new Coupon(Guid.NewGuid(), "Coupon2", "Desc2", "CODE2", 20m, 0, 0, new[] { "PC3", "PC4" }),
            new Coupon(Guid.NewGuid(), "Coupon3", "Desc3", "CODE3", 30m, 0, 0, new[] { "PC5", "PC6" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        Assert.Equal(3, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_AllSharedProductCodes_ReturnsZero()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2" }),
            new Coupon(Guid.NewGuid(), "Coupon2", "Desc2", "CODE2", 20m, 0, 0, new[] { "PC1", "PC2" }),
            new Coupon(Guid.NewGuid(), "Coupon3", "Desc3", "CODE3", 30m, 0, 0, new[] { "PC1", "PC2" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_MixedScenario_ReturnsCorrectCount()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2", "PC3" }),
            new Coupon(Guid.NewGuid(), "Coupon2", "Desc2", "CODE2", 20m, 0, 0, new[] { "PC2", "PC3" }),
            new Coupon(Guid.NewGuid(), "Coupon3", "Desc3", "CODE3", 30m, 0, 0, new[] { "PC3", "PC4" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        // Coupon1 has unique PC1, Coupon3 has unique PC4, Coupon2 has no unique codes
        Assert.Equal(2, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_CaseInsensitive_WorksCorrectly()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "pc1", "PC2" }),
            new Coupon(Guid.NewGuid(), "Coupon2", "Desc2", "CODE2", 20m, 0, 0, new[] { "PC1", "pc2" }),
            new Coupon(Guid.NewGuid(), "Coupon3", "Desc3", "CODE3", 30m, 0, 0, new[] { "PC3" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        // Only Coupon3 has unique product code (PC3)
        Assert.Equal(1, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_ComplexScenario_ReturnsCorrectCount()
    {
        var coupons = new List<Coupon>
        {
            new Coupon(Guid.NewGuid(), "Coupon1", "Desc1", "CODE1", 10m, 0, 0, new[] { "TRUCK", "AMBU", "CAR" }),
            new Coupon(Guid.NewGuid(), "Coupon2", "Desc2", "CODE2", 20m, 0, 0, new[] { "TRUCK", "AMBU" }),
            new Coupon(Guid.NewGuid(), "Coupon3", "Desc3", "CODE3", 30m, 0, 0, new[] { "BIKE", "SCOOTER" }),
            new Coupon(Guid.NewGuid(), "Coupon4", "Desc4", "CODE4", 40m, 0, 0, new[] { "PLANE" }),
            new Coupon(Guid.NewGuid(), "Coupon5", "Desc5", "CODE5", 50m, 0, 0, new[] { "TRUCK", "PLANE" })
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(coupons);

        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();

        // Coupon1 has unique "CAR"
        // Coupon3 has unique "BIKE" and "SCOOTER"
        // Coupon4 and Coupon5 share "PLANE", so neither has unique codes from it
        // Total: 2 coupons with unique product codes
        Assert.Equal(2, result);
    }
}
