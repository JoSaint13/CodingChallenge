using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using NSubstitute;
using Shouldly;
using System.Collections;

namespace CodingChallenge.WebApi.Tests.Unit;

public class PerformanceChallengeTests
{
    // TODO-002-Continuation: Unit tests rewritten using xUnit and NSubstitute with modern C# features
    // Data-driven tests using Theory, MemberData, and ClassData for comprehensive coverage
    //
    // INSTRUCTIONS: This test class demonstrates modern C# testing patterns:
    // 1. [Theory] with [MemberData] for complex test scenarios with descriptive names
    // 2. [Theory] with [InlineData] for simple parameterized tests
    // 3. [Theory] with [ClassData] for reusable test data across multiple test classes
    // 4. NSubstitute mocking framework instead of Moq for cleaner syntax
    // 5. Shouldly assertion library for more readable and expressive assertions
    // 6. Collection expressions and modern C# syntax throughout
    // 7. Comprehensive edge case coverage with data-driven approach
    // 8. Performance validation with configurable time limits
    // 9. Clear test documentation through parameter names and descriptions

    [Theory]
    [MemberData(nameof(BasicScenarioTestData))]
    public void CountCouponsWithUniqueProductCodes_BasicScenarios_ReturnsExpectedCount(
        IEnumerable<Coupon> coupons, int expectedCount, string scenario)
    {
        // Arrange
        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        result.ShouldBe(expectedCount);
        // Note: scenario parameter provides test documentation for xUnit output
        scenario.ShouldNotBeNullOrEmpty("Test scenario should be documented");
    }

    [Theory]
    [MemberData(nameof(CaseInsensitiveTestData))]
    public void CountCouponsWithUniqueProductCodes_CaseInsensitiveScenarios_WorksCorrectly(
        string[] productCodes1, string[] productCodes2, int expectedCount, string scenario)
    {
        // Arrange
        var coupons = new List<Coupon>
        {
            new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, productCodes1),
            new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, productCodes2)
        };

        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        result.ShouldBe(expectedCount);
        // Note: scenario parameter provides test documentation for xUnit output
        scenario.ShouldNotBeNullOrEmpty("Test scenario should be documented");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(100)]
    public void CountCouponsWithUniqueProductCodes_AllUniqueCoupons_ReturnsCorrectCount(int couponCount)
    {
        // Arrange - Generate test data using modern C# collection expressions
        var coupons = GenerateUniqueCoupons(couponCount);

        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert - All coupons should have unique products
        result.ShouldBe(couponCount);
    }

    [Theory]
    [MemberData(nameof(ComplexScenarioTestData))]
    public void CountCouponsWithUniqueProductCodes_ComplexScenarios_ReturnsCorrectCount(
        List<Coupon> coupons, int expectedCount, string description)
    {
        // Arrange
        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert
        result.ShouldBe(expectedCount);
        // Note: description parameter provides test documentation for xUnit output
        description.ShouldNotBeNullOrEmpty("Test description should be provided");
    }

    [Theory]
    [ClassData(typeof(PerformanceTestData))]
    public void CountCouponsWithUniqueProductCodes_PerformanceScenarios_CompletesWithinTimeLimit(
        int couponCount, int maxTimeMs, string description)
    {
        // Arrange
        var coupons = GenerateTestCouponsWithOverlaps(couponCount);

        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns(coupons);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var result = challenge.CountCouponsWithUniqueProductCodes();
        stopwatch.Stop();

        // Assert
        result.ShouldBeGreaterThanOrEqualTo(0, "Result should be non-negative");
        stopwatch.ElapsedMilliseconds.ShouldBeLessThan(maxTimeMs,
            $"Performance test failed for {description}: took {stopwatch.ElapsedMilliseconds}ms, expected < {maxTimeMs}ms");
    }

    [Fact]
    public void CountCouponsWithUniqueProductCodes_RepositoryCalledOnce_VerifiesInteraction()
    {
        // Arrange
        var mockRepo = Substitute.For<IPerformanceChallengeRepository>();
        mockRepo.GetAll().Returns([]);
        var challenge = new PerformanceChallenge(mockRepo);

        // Act
        challenge.CountCouponsWithUniqueProductCodes();

        // Assert - Verify repository was called exactly once using NSubstitute
        mockRepo.Received(1).GetAll();
    }

    // Data providers for data-driven tests
    public static IEnumerable<object[]> BasicScenarioTestData()
    {
        // Empty list scenario
        yield return [Enumerable.Empty<Coupon>(), 0, "Empty coupon list"];

        // Single coupon scenario
        yield return [
            new[]
            {
                new Coupon(Guid.NewGuid(), "Test", "Test", "CODE1", 10m, 0, 0, ["PRODUCT1", "PRODUCT2"])
            },
            1,
            "Single coupon with unique products"
        ];

        // Documentation example scenario
        yield return [
            new[]
            {
                new Coupon(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, ["PC1", "PC2", "PC3"]),
                new Coupon(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, ["PC2", "PC3"])
            },
            1,
            "Documentation example: Only Coupon1 has unique product PC1"
        ];

        // All products shared scenario
        yield return [
            new[]
            {
                new Coupon(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, ["PC1", "PC2"]),
                new Coupon(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, ["PC1", "PC2"]),
                new Coupon(Guid.NewGuid(), "Coupon3", "Test", "CODE3", 10m, 0, 0, ["PC1", "PC2"])
            },
            0,
            "All products shared between coupons"
        ];
    }

    public static IEnumerable<object[]> CaseInsensitiveTestData()
    {
        yield return [
            new[] { "PRODUCT1", "product2" },
            new[] { "Product1", "PRODUCT3" },
            2,
            "Case insensitive matching - both coupons have unique products"
        ];

        yield return [
            new[] { "ABC", "DEF" },
            new[] { "abc", "GHI" },
            2,
            "Mixed case matching - both have unique products"
        ];

        yield return [
            new[] { "SHARED1", "UNIQUE1" },
            new[] { "shared1", "UNIQUE2" },
            2,
            "One shared (case insensitive), both have unique"
        ];

        yield return [
            new[] { "SAME", "same" },
            new[] { "Same", "SAME" },
            0,
            "All products are the same (case insensitive)"
        ];
    }

    public static IEnumerable<object[]> ComplexScenarioTestData()
    {
        // Complex mixed scenario with multiple overlaps
        yield return [
            new List<Coupon>
            {
                // Coupon1: PC1(unique), PC2(shared), PC3(shared)
                new(Guid.NewGuid(), "Coupon1", "Test", "CODE1", 10m, 0, 0, ["PC1", "PC2", "PC3"]),
                // Coupon2: PC2(shared), PC3(shared), PC4(unique)
                new(Guid.NewGuid(), "Coupon2", "Test", "CODE2", 10m, 0, 0, ["PC2", "PC3", "PC4"]),
                // Coupon3: PC2(shared), PC5(unique)
                new(Guid.NewGuid(), "Coupon3", "Test", "CODE3", 10m, 0, 0, ["PC2", "PC5"]),
                // Coupon4: PC6(shared), PC7(shared)
                new(Guid.NewGuid(), "Coupon4", "Test", "CODE4", 10m, 0, 0, ["PC6", "PC7"]),
                // Coupon5: PC6(shared), PC7(shared) - no unique products
                new(Guid.NewGuid(), "Coupon5", "Test", "CODE5", 10m, 0, 0, ["PC6", "PC7"])
            },
            3,
            "Complex scenario: Coupon1(PC1), Coupon2(PC4), Coupon3(PC5) have unique products = 3"
        ];

        // Overlapping chains scenario
        yield return [
            new List<Coupon>
            {
                new(Guid.NewGuid(), "C1", "Test", "CODE1", 10m, 0, 0, ["A", "B"]),
                new(Guid.NewGuid(), "C2", "Test", "CODE2", 10m, 0, 0, ["B", "C"]),
                new(Guid.NewGuid(), "C3", "Test", "CODE3", 10m, 0, 0, ["C", "D"]),
                new(Guid.NewGuid(), "C4", "Test", "CODE4", 10m, 0, 0, ["D", "E"])
            },
            2,
            "Chain scenario: Only C1(A) and C4(E) have unique products, middle ones share all products"
        ];

        // Star pattern scenario
        yield return [
            new List<Coupon>
            {
                new(Guid.NewGuid(), "Center", "Test", "CODE0", 10m, 0, 0, ["SHARED"]),
                new(Guid.NewGuid(), "Spoke1", "Test", "CODE1", 10m, 0, 0, ["SHARED", "UNIQUE1"]),
                new(Guid.NewGuid(), "Spoke2", "Test", "CODE2", 10m, 0, 0, ["SHARED", "UNIQUE2"]),
                new(Guid.NewGuid(), "Spoke3", "Test", "CODE3", 10m, 0, 0, ["SHARED", "UNIQUE3"])
            },
            3,
            "Star pattern: Center has no unique, 3 spokes have unique products"
        ];
    }

    // Helper methods using modern C# features
    private static List<Coupon> GenerateUniqueCoupons(int count)
    {
        return Enumerable.Range(0, count)
            .Select(i => new Coupon(
                Guid.NewGuid(),
                $"Coupon{i}",
                "Test Description",
                $"CODE{i}",
                10m,
                0,
                0,
                [$"UNIQUE_PRODUCT_{i}_{Guid.NewGuid()}"]))
            .ToList();
    }

    private static List<Coupon> GenerateTestCouponsWithOverlaps(int count)
    {
        var coupons = new List<Coupon>();

        for (int i = 0; i < count; i++)
        {
            // Create some overlapping and some unique product codes
            var productCodes = new List<string>
            {
                $"UNIQUE_{i}",  // Each coupon has one unique product
                "SHARED_COMMON" // All coupons share this product
            };

            // Add some additional shared products for complexity
            if (i % 2 == 0) productCodes.Add("SHARED_EVEN");
            if (i % 3 == 0) productCodes.Add("SHARED_THIRD");

            coupons.Add(new Coupon(
                Guid.NewGuid(),
                $"Coupon{i}",
                $"Test Description {i}",
                $"CODE{i}",
                10m + i,
                0,
                0,
                [.. productCodes]));
        }

        return coupons;
    }
}

// Class data provider for performance tests
public class PerformanceTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return [100, 50, "Small dataset (100 coupons)"];
        yield return [1000, 200, "Medium dataset (1000 coupons)"];
        yield return [5000, 500, "Large dataset (5000 coupons)"];
        yield return [10000, 1000, "Extra large dataset (10000 coupons)"];
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
