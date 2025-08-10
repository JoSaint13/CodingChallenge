using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Additional_Challenges;

public class PerformanceChallenge(IPerformanceChallengeRepository repo)
{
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
        var coupons = repo.GetAll();

        // Optimized O(n) algorithm using modern C# features

        // Step 1: Build frequency map using LINQ GroupBy and ToDictionary - O(n * m)
        var productCodeFrequency = coupons
            .SelectMany(coupon => coupon.ProductCodes)
            .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        // Step 2: Count coupons with unique product codes using LINQ - O(n * m)
        return coupons.Count(coupon =>
            coupon.ProductCodes.Any(code =>
                productCodeFrequency.GetValueOrDefault(code, 0) == 1));
    }
}