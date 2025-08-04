using Microsoft.EntityFrameworkCore;
using CodingChallenge.WebApi.Data;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;
using Shouldly;

namespace CodingChallenge.WebApi.Tests.Unit.Services;

/// <summary>
/// Tests for Entity Framework repository with optimistic concurrency
/// </summary>
public class CouponRepositoryEfTests : IDisposable
{
    private readonly CouponDbContext _context;
    private readonly CouponRepository _repository;

    public CouponRepositoryEfTests()
    {
        var options = new DbContextOptionsBuilder<CouponDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB per test
            .Options;

        _context = new CouponDbContext(options);
        _repository = new CouponRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task CreateAsync_ValidCoupon_ReturnsTrue()
    {
        // Arrange
        var coupon = CreateTestCoupon();

        // Act
        var result = await _repository.CreateAsync(coupon);

        // Assert
        result.ShouldBeTrue();

        var retrieved = await _repository.GetByIdAsync(coupon.Id);
        retrieved.ShouldNotBeNull();
        retrieved.ShouldBeEquivalentTo(coupon);
    }

    [Fact]
    public async Task CreateAsync_DuplicateCouponCode_ReturnsFalse()
    {
        // Arrange
        var coupon1 = CreateTestCoupon("DUPLICATE");
        var coupon2 = CreateTestCoupon("DUPLICATE"); // Same code, different ID

        // Act
        var result1 = await _repository.CreateAsync(coupon1);
        var result2 = await _repository.CreateAsync(coupon2);

        // Assert
        result1.ShouldBeTrue();
        result2.ShouldBeFalse();
    }

    [Fact]
    public async Task GetByCouponCodeAsync_CaseInsensitive_ReturnsCorrectCoupon()
    {
        // Arrange
        var coupon = CreateTestCoupon("TEST123");
        await _repository.CreateAsync(coupon);

        // Act & Assert - Test various case combinations
        var result1 = await _repository.GetByCouponCodeAsync("TEST123");
        var result2 = await _repository.GetByCouponCodeAsync("test123");
        var result3 = await _repository.GetByCouponCodeAsync("Test123");
        var result4 = await _repository.GetByCouponCodeAsync("tEsT123");

        // All should return the same coupon
        result1.ShouldNotBeNull();
        result2.ShouldBeEquivalentTo(result1);
        result3.ShouldBeEquivalentTo(result1);
        result4.ShouldBeEquivalentTo(result1);
    }

    [Fact]
    public async Task IncrementUsageAsync_ValidCoupon_IncrementsUsage()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 1, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.IncrementUsageAsync(coupon.Id);

        // Assert
        result.ShouldBeTrue();
        var updated = await _repository.GetByIdAsync(coupon.Id);
        updated!.Usages.ShouldBe(2);
    }

    [Fact]
    public async Task IncrementUsageAsync_ExceedsMaxUsages_ReturnsFalse()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 5, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.IncrementUsageAsync(coupon.Id);

        // Assert
        result.ShouldBeFalse();
        var unchanged = await _repository.GetByIdAsync(coupon.Id);
        unchanged!.Usages.ShouldBe(5); // Should remain unchanged
    }

    [Fact]
    public async Task IncrementUsageAsync_UnlimitedUsage_IncrementsCorrectly()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 100, maxUsages: 0); // MaxUsages = 0 means unlimited
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.IncrementUsageAsync(coupon.Id);

        // Assert
        result.ShouldBeTrue();
        var updated = await _repository.GetByIdAsync(coupon.Id);
        updated!.Usages.ShouldBe(101);
    }

    [Theory]
    [InlineData(2, 1)] // Can decrement from 2 to 1
    [InlineData(1, 0)] // Can decrement from 1 to 0
    public async Task DecrementUsageAsync_ValidDecrement_ReturnsTrue(int initialUsage, int expectedUsage)
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: initialUsage, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.DecrementUsageAsync(coupon.Id);

        // Assert
        result.ShouldBeTrue();
        var updated = await _repository.GetByIdAsync(coupon.Id);
        updated!.Usages.ShouldBe(expectedUsage);
    }

    [Fact]
    public async Task DecrementUsageAsync_AlreadyZeroUsage_ReturnsFalse()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 0, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.DecrementUsageAsync(coupon.Id);

        // Assert
        result.ShouldBeFalse();
        var unchanged = await _repository.GetByIdAsync(coupon.Id);
        unchanged!.Usages.ShouldBe(0);
    }

    [Fact]
    public async Task ConcurrentIncrementUsage_OptimisticConcurrency_HandledCorrectly()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 0, maxUsages: 50);
        await _repository.CreateAsync(coupon);

        // Act - Simulate concurrent increment operations
        var tasks = Enumerable.Range(0, 10).Select(async _ =>
        {
            return await _repository.IncrementUsageAsync(coupon.Id);
        });

        var results = await Task.WhenAll(tasks);

        // Assert
        var successCount = results.Count(r => r);
        successCount.ShouldBeGreaterThan(0); // At least some should succeed

        var finalCoupon = await _repository.GetByIdAsync(coupon.Id);
        finalCoupon!.Usages.ShouldBe(successCount); // Usage should match successful increments
    }

    [Fact]
    public async Task UpdateAsync_ChangeCouponCode_UpdatesSuccessfully()
    {
        // Arrange
        var coupon = CreateTestCoupon("ORIGINAL");
        await _repository.CreateAsync(coupon);

        var updatedCoupon = coupon with { CouponCode = "UPDATED" };

        // Act
        var result = await _repository.UpdateAsync(updatedCoupon);

        // Assert
        result.ShouldBeTrue();

        var retrieved = await _repository.GetByIdAsync(coupon.Id);
        retrieved!.CouponCode.ShouldBe("UPDATED");

        // Original code should not exist anymore
        var originalCodeResult = await _repository.GetByCouponCodeAsync("ORIGINAL");
        originalCodeResult.ShouldBeNull();
    }

    [Fact]
    public async Task UpdateAsync_ChangeToExistingCouponCode_ReturnsFalse()
    {
        // Arrange
        var coupon1 = CreateTestCoupon("FIRST");
        var coupon2 = CreateTestCoupon("SECOND");
        await _repository.CreateAsync(coupon1);
        await _repository.CreateAsync(coupon2);

        // Try to change coupon2's code to coupon1's code
        var updatedCoupon2 = coupon2 with { CouponCode = "FIRST" };

        // Act
        var result = await _repository.UpdateAsync(updatedCoupon2);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [InlineData("test", "TEST", true)]
    [InlineData("Test", "test", true)]
    [InlineData("ABC", "abc", true)]
    [InlineData("test", "different", false)]
    public async Task ExistsAsync_CaseInsensitive_ReturnsCorrectResult(string storedCode, string searchCode, bool shouldExist)
    {
        // Arrange
        var coupon = CreateTestCoupon(storedCode);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.ExistsAsync(searchCode);

        // Assert
        result.ShouldBe(shouldExist);
    }

    [Fact]
    public async Task CanUseAsync_WithinLimits_ReturnsTrue()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 3, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.CanUseAsync(coupon.Id);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public async Task CanUseAsync_AtLimit_ReturnsFalse()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 5, maxUsages: 5);
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.CanUseAsync(coupon.Id);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public async Task CanUseAsync_UnlimitedUsage_ReturnsTrue()
    {
        // Arrange
        var coupon = CreateTestCoupon(usages: 1000, maxUsages: 0); // Unlimited
        await _repository.CreateAsync(coupon);

        // Act
        var result = await _repository.CanUseAsync(coupon.Id);

        // Assert
        result.ShouldBeTrue();
    }

    // Helper method to create test coupons
    private static Coupon CreateTestCoupon(string couponCode = "TEST123", int usages = 0, int maxUsages = 5)
    {
        return new Coupon(
            Id: Guid.NewGuid(),
            Name: "Test Coupon",
            Description: "Test Description",
            CouponCode: couponCode,
            Price: 10.50m,
            MaxUsages: maxUsages,
            Usages: usages,
            ProductCodes: ["PRODUCT1", "PRODUCT2"]
        );
    }
}
