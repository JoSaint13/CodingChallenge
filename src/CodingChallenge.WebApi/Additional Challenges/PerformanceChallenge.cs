using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Additional_Challenges;

public class PerformanceChallenge
{
    private readonly IPerformanceChallengeRepository _repo;

    public PerformanceChallenge(IPerformanceChallengeRepository repo)
    {
        _repo = repo;
    }

    // TODO-001: Challenge: This code is really slow. Can you refactor it in such a way that it is much faster?
    // TODO-002: Challenge: Can you write unit tests that test all possible scenarios.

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
        var coupons = _repo.GetAll().ToList();
        if (coupons.Count == 0) return 0;

        // Build frequency map of product codes (case-insensitive)
        var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in coupons)
        {
            foreach (var code in c.ProductCodes)
            {
                if (freq.TryGetValue(code, out var count))
                    freq[code] = count + 1;
                else
                    freq[code] = 1;
            }
        }

        // Count coupons having at least one code with freq==1
        var result = 0;
        foreach (var c in coupons)
        {
            var hasUnique = c.ProductCodes.Any(code => freq.TryGetValue(code, out var count) && count == 1);
            if (hasUnique) result++;
        }
        return result;
    }
}