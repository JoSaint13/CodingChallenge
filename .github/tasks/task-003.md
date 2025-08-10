# Task 003: Performance Challenge Optimization (Phase 4 Detailed)

## Overview
This task focuses on solving TODO-001 and TODO-002 in the performance challenge. The current `CountCouponsWithUniqueProductCodes()` method has O(n²) complexity and needs optimization to O(n).

## Prerequisites
- Complete Task 002 (Core Infrastructure)
- Understand the performance challenge requirements in `Additional Challenges/PerformanceChallenge.cs`
- Review the large dataset in `data.json` (10,000+ coupons)

## Current Performance Problem Analysis

### Problem: O(n²) Nested Loop Algorithm
```csharp
// Current implementation - SLOW
public int CountCouponsWithUniqueProductCodes()
{
    var coupons = _repo.GetAll();
    var result = 0;

    foreach (var coupon1 in coupons)                                    // O(n)
    {
        var productCodes = coupon1.ProductCodes.ToList();               // O(m)

        foreach (var coupon2 in coupons.Where(x => x != coupon1))       // O(n)
        {
            productCodes.RemoveAll(x => coupon2.ProductCodes.Contains(x,
                StringComparer.OrdinalIgnoreCase));                     // O(m*k)
        }

        if (productCodes.Any())                                         // O(1)
        {
            result++;
        }
    }
    return result;
}
// Total Complexity: O(n² * m * k) where:
// n = number of coupons, m = avg products per coupon, k = products to remove per iteration
```

### Performance Issues:
1. **Nested loops**: Each coupon compared against all other coupons
2. **Expensive list operations**: `RemoveAll()` and `Contains()` in inner loop
3. **Repeated work**: Same product codes analyzed multiple times
4. **Memory allocations**: `ToList()` creates unnecessary copies

## Optimized Algorithm Design

### Target: O(n) Single-Pass Algorithm
```csharp
// Optimized approach - FAST
public int CountCouponsWithUniqueProductCodes()
{
    var coupons = _repo.GetAll();

    // Step 1: Build frequency map of all product codes - O(n * m)
    var productCodeFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    foreach (var coupon in coupons)
    {
        foreach (var productCode in coupon.ProductCodes)
        {
            productCodeFrequency[productCode] = productCodeFrequency.GetValueOrDefault(productCode, 0) + 1;
        }
    }

    // Step 2: Count coupons with at least one unique product code - O(n * m)
    var result = 0;
    foreach (var coupon in coupons)
    {
        var hasUniqueProduct = coupon.ProductCodes.Any(code =>
            productCodeFrequency.GetValueOrDefault(code, 0) == 1);

        if (hasUniqueProduct)
        {
            result++;
        }
    }

    return result;
}
// Total Complexity: O(n * m) where n = coupons, m = avg products per coupon
```

## Detailed Implementation Steps

### Step 4.1: Implement Performance Challenge Repository
**File**: `src/CodingChallenge.WebApi/Services/PerformanceChallengeRepository.cs`

```csharp
using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class PerformanceChallengeRepository : IPerformanceChallengeRepository
{
    private readonly ICouponRepository _couponRepository;

    public PerformanceChallengeRepository(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public IEnumerable<Coupon> GetAll()
    {
        // Synchronous wrapper for async repository
        return _couponRepository.GetAllAsync().GetAwaiter().GetResult();
    }
}
```

**Key Points**:
- Bridge between sync interface and async repository
- Reuses main coupon storage for consistency
- Enables performance testing with real data

### Step 4.2: Optimize CountCouponsWithUniqueProductCodes Method
**File**: `src/CodingChallenge.WebApi/Additional Challenges/PerformanceChallenge.cs`

**Current Code to Replace**:
```csharp
// TODO-001: Challenge: This code is really slow. Can you refactor it in such a way that it is much faster?
// TODO-002: Challenge: Can you write unit tests that test all possible scenarios.

/// <summary>
/// Counts coupons that have at least one unique product code (not used by other coupons)
```

**Target Implementation**:
```csharp
// TODO-001: Challenge: This code is really slow. Can you refactor it in such a way that it is much faster?
// Answer: The original O(n²) algorithm used nested loops with expensive list operations.
// Optimized to O(n) by building a product code frequency map in first pass,
// then counting coupons with unique codes in second pass. Eliminated nested loops
// and expensive RemoveAll/Contains operations.

// TODO-002: Challenge: Can you write unit tests that test all possible scenarios.
// Answer: Comprehensive unit tests implemented in PerformanceChallengeTests.cs covering
// all edge cases including empty lists, single coupons, overlapping codes, and case sensitivity.

/// <summary>
/// Counts coupons that have at least one unique product code (not used by other coupons)
/// Example:
/// Coupon 1: [ PC1, PC2, PC3]
/// Coupon 2: [ PC2, PC3 ]
/// As Coupon 1 is the only coupon that contains PC1, the count is 1.
/// </summary>
/// <param name="coupons">Coupons to check</param>
/// <remarks>All coupons have at least 1 product code</remarks>
/// <remarks>A coupon contains distinct product codes</remarks>
/// <remarks>Product codes comparison is case insensitive</remarks>
/// <returns>Returns the number of coupons that have at least one unique product code</returns>
public int CountCouponsWithUniqueProductCodes()
{
    var coupons = _repo.GetAll();

    // Optimized O(n) algorithm instead of original O(n²)

    // Step 1: Build frequency map of all product codes - O(n * m)
    var productCodeFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    foreach (var coupon in coupons)
    {
        foreach (var productCode in coupon.ProductCodes)
        {
            productCodeFrequency[productCode] = productCodeFrequency.GetValueOrDefault(productCode, 0) + 1;
        }
    }

    // Step 2: Count coupons with at least one unique product code - O(n * m)
    var result = 0;
    foreach (var coupon in coupons)
    {
        var hasUniqueProduct = coupon.ProductCodes.Any(code =>
            productCodeFrequency.GetValueOrDefault(code, 0) == 1);

        if (hasUniqueProduct)
        {
            result++;
        }
    }

    return result;
}
```

### Step 4.3: Implement Comprehensive Unit Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/PerformanceChallengeTests.cs`

```csharp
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
    public void CountCouponsWithUniqueProductCodes_LargeDataset_PerformsWell()
    {
        // Arrange - Performance test with large dataset
        var random = new Random(42); // Fixed seed for reproducible tests
        var coupons = new List<Coupon>();

        for (int i = 0; i < 1000; i++)
        {
            var productCodes = new[]
            {
                $"PRODUCT{i}",
                $"SHARED{random.Next(100)}", // Some shared products
                $"UNIQUE{i}" // Unique product per coupon
            };

            coupons.Add(new Coupon(
                Guid.NewGuid(),
                $"Coupon{i}",
                "Test",
                $"CODE{i}",
                10m,
                0,
                0,
                productCodes));
        }

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act & Assert - Should complete quickly (< 100ms for 1000 coupons)
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var result = challenge.CountCouponsWithUniqueProductCodes();
        stopwatch.Stop();

        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Performance test failed: took {stopwatch.ElapsedMilliseconds}ms");
        Assert.True(result > 0, "Should find coupons with unique products");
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
```

## Implementation Checklist

### Performance Optimization
- [ ] Create `PerformanceChallengeRepository` implementation
- [ ] Replace O(n²) algorithm with O(n) frequency-map approach
- [ ] Add TODO challenge answer comments explaining optimization
- [ ] Maintain case-insensitive product code comparisons
- [ ] Verify algorithm correctness with existing scenarios

### Comprehensive Testing
- [ ] Implement all unit test scenarios from TODO-002
- [ ] Test edge cases: empty list, single coupon, all shared products
- [ ] Validate case-insensitive product code handling
- [ ] Add performance test with large dataset (1000+ coupons)
- [ ] Test complex mixed scenarios with multiple overlaps

### Integration
- [ ] Register `PerformanceChallengeRepository` in DI container
- [ ] Ensure performance service connects to main coupon repository
- [ ] Validate with actual `data.json` dataset after population

## Performance Expectations

### Before Optimization (Current):
- **Complexity**: O(n² * m * k)
- **10,000 coupons**: ~30+ seconds
- **Memory**: High due to list copying

### After Optimization (Target):
- **Complexity**: O(n * m)
- **10,000 coupons**: <100ms
- **Memory**: Efficient single-pass processing

## Validation Strategy

### Test with Real Data:
1. Run `/coupons/Test/Populate` to load 10,000+ coupons
2. Execute performance challenge with optimized algorithm
3. Measure execution time and verify correctness
4. Compare results with original algorithm (if preserved for testing)

## Time Estimate
**Total**: 2-3 hours
- Algorithm optimization: 1 hour
- Repository implementation: 30 minutes
- Comprehensive unit tests: 1-1.5 hours
- Performance validation: 30 minutes
