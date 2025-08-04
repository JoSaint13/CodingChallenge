using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;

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
