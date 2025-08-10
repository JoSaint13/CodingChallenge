using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

/// <summary>
/// Performance challenge repository that bridges sync interface with async EF repository
/// </summary>
public class PerformanceChallengeRepository(ICouponRepository couponRepository) : IPerformanceChallengeRepository
{
    public IEnumerable<Coupon> GetAll()
    {
        // Synchronous wrapper for async repository
        // Note: In production, consider making IPerformanceChallengeRepository async
        return couponRepository.GetAllAsync().GetAwaiter().GetResult();
    }
}
