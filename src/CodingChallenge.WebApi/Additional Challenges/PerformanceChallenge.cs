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
    // Answer: The original code had O(n²) time complexity because it was iterating through all coupons for each coupon.
    // Additionally, for each pair of coupons, it was doing a Contains check on arrays which is O(m) where m is the number of product codes.
    // The new implementation uses a Dictionary to count product code occurrences in O(n*m) time, then checks each coupon once in O(n*m) time.
    // This reduces the overall complexity from O(n²*m) to O(n*m), which is significantly faster for large datasets.
    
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

        if (!coupons.Any())
            return 0;

        var productCodeOccurrences = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        
        foreach (var coupon in coupons)
        {
            foreach (var productCode in coupon.ProductCodes)
            {
                if (!productCodeOccurrences.TryAdd(productCode, 1))
                {
                    productCodeOccurrences[productCode]++;
                }
            }
        }

        var result = 0;

        foreach (var coupon in coupons)
        {
            var hasUniqueProductCode = coupon.ProductCodes
                .Any(productCode => productCodeOccurrences[productCode] == 1);

            if (hasUniqueProductCode)
            {
                result++;
            }
        }

        return result;
    }
}