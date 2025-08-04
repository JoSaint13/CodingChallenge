using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.WebApi.Controllers;

[ApiController]
[Route("Test/[controller]")]
public class PerformanceTestController : ControllerBase
{
    private readonly PerformanceChallenge _performanceChallenge;

    public PerformanceTestController(PerformanceChallenge performanceChallenge)
    {
        _performanceChallenge = performanceChallenge;
    }

    [HttpGet("count-unique")]
    public ActionResult<object> CountCouponsWithUniqueProductCodes()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var result = _performanceChallenge.CountCouponsWithUniqueProductCodes();
        stopwatch.Stop();

        return Ok(new
        {
            result = result,
            executionTimeMs = stopwatch.ElapsedMilliseconds,
            message = $"Found {result} coupons with unique product codes in {stopwatch.ElapsedMilliseconds}ms"
        });
    }
}
