using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;

namespace CodingChallenge.WebApi.Services;

public class PerformanceChallengeRepository(ICouponRepository couponRepository) : IPerformanceChallengeRepository
{
    public IEnumerable<Coupon> GetAll()
    {
        // Synchronous wrapper for async repository
        return couponRepository.GetAllAsync().GetAwaiter().GetResult();
    }
}
