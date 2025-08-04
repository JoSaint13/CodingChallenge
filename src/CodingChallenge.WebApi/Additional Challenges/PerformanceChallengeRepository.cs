using CodingChallenge.WebApi.Domain.Interfaces;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Additional_Challenges;

public class PerformanceChallengeRepository : IPerformanceChallengeRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public PerformanceChallengeRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public IEnumerable<Coupon> GetAll()
    {
        var entities = _unitOfWork.Coupons.GetAllAsync().GetAwaiter().GetResult();
        return entities.Select(e => new Coupon(
            e.Id,
            e.Name,
            e.Description,
            e.CouponCode,
            e.Price,
            e.MaxUsages,
            e.Usages,
            e.ProductCodes.ToArray()));
    }
}