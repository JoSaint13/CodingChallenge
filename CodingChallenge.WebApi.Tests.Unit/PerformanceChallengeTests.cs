using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using Moq;

namespace CodingChallenge.WebApi.Tests.Unit;

public class PerformanceChallengeTests
{
    // TODO-002-Continuation: Please write your unit tests here

    [Fact]
    public void CountCouponsWithUniqueProductCodes_EmptyList_ReturnsZero()
    {
        // Arrange
        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(new List<Coupon>());
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_SingleCoupon_ReturnsOne()
    {
        // Arrange
        var coupons = new List<Coupon>
        {
            new(Guid.NewGuid(), "Test", "Test", "CODE1", 10m, 0, 0, new[] { "PRODUCT1", "PRODUCT2" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_OverlappingProducts_ReturnsCorrectCount()
    {
        // Arrange - Scenario from method documentation
        var coupons = new List<Coupon>
        {
            new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2", "PC3" }),
            new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, new[] { "PC2", "PC3" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert - Only Coupon1 has unique product PC1
        Assert.Equal(1, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_AllProductsShared_ReturnsZero()
    {
        // Arrange
        var coupons = new List<Coupon>
        {
            new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2" }),
            new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, new[] { "PC1", "PC2" }),
            new(Guid.NewGuid(), "Coupon3", "Test", "CODE3", 10m, 0, 0, new[] { "PC1", "PC2" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_CaseInsensitiveProducts_WorksCorrectly()
    {
        // Arrange - Test case-insensitive product code matching
        var coupons = new List<Coupon>
        {
            new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, new[] { "PRODUCT1", "product2" }),
            new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, new[] { "Product1", "PRODUCT3" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert - Both coupons have unique products (product2 and PRODUCT3)
        Assert.Equal(2, result);
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_ComplexMixedScenario_ReturnsCorrectCount()
    {
        // Arrange - Complex scenario with multiple overlaps
        var coupons = new List<Coupon>
        {
            // Coupon1: PC1(unique), PC2(shared), PC3(shared)
            new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2", "PC3" }),
            // Coupon2: PC2(shared), PC3(shared), PC4(unique)
            new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, new[] { "PC2", "PC3", "PC4" }),
            // Coupon3: PC2(shared), PC5(unique)
            new(Guid.NewGuid(), "Coupon3", "Test", "CODE3", 10m, 0, 0, new[] { "PC2", "PC5" }),
            // Coupon4: PC6(shared), PC7(shared)
            new(Guid.NewGuid(), "Coupon4", "Test", "CODE4", 10m, 0, 0, new[] { "PC6", "PC7" }),
            // Coupon5: PC6(shared), PC7(shared) - no unique products
            new(Guid.NewGuid(), "Coupon5", "Test", "CODE5", 10m, 0, 0, new[] { "PC6", "PC7" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert - Coupon1(PC1), Coupon2(PC4), Coupon3(PC5) have unique products = 3
        Assert.Equal(3, result);
    }
}
