using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;
    private readonly ILogger<CouponsController> _logger;

    public CouponsController(ICouponService couponService, ILogger<CouponsController> logger)
    {
        _couponService = couponService ?? throw new ArgumentNullException(nameof(couponService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet]
    public async Task<ActionResult<Coupon>> GetCouponByCouponCode([Required] string couponCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                return BadRequest("Coupon code is required");
            }

            var coupon = await _couponService.GetByCouponCodeAsync(couponCode);
            
            if (coupon == null)
            {
                return NotFound($"Coupon with code '{couponCode}' not found");
            }

            return Ok(coupon);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving coupon by code {CouponCode}", couponCode);
            return StatusCode(500, "An error occurred while retrieving the coupon");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Coupon>> GetCoupon(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid coupon ID");
            }

            var coupon = await _couponService.GetByIdAsync(id);
            
            if (coupon == null)
            {
                return NotFound($"Coupon with ID '{id}' not found");
            }

            return Ok(coupon);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving coupon by ID {CouponId}", id);
            return StatusCode(500, "An error occurred while retrieving the coupon");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Coupon>> CreateOrUpdateCoupon(Guid id, [FromBody] Coupon request)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid coupon ID");
            }

            if (request == null)
            {
                return BadRequest("Request body is required");
            }

            if (id != request.Id)
            {
                return BadRequest("ID in URL does not match ID in request body");
            }

            var result = await _couponService.CreateOrUpdateAsync(id, request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for coupon {CouponId}", id);
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation for coupon {CouponId}", id);
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating/updating coupon {CouponId}", id);
            return StatusCode(500, "An error occurred while processing the coupon");
        }
    }

    [HttpPut("{id}/usage")]
    public async Task<ActionResult<Coupon>> UpdateCouponUsage(Guid id, [FromBody] UpdateUsageRequest request)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid coupon ID");
            }

            if (request == null)
            {
                return BadRequest("Request body is required");
            }

            Coupon result;
            if (request.Increment)
            {
                result = await _couponService.IncrementUsageAsync(id);
            }
            else
            {
                result = await _couponService.DecrementUsageAsync(id);
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation for coupon usage update {CouponId}", id);
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating coupon usage {CouponId}", id);
            return StatusCode(500, "An error occurred while updating coupon usage");
        }
    }

    #region All code below is not going to be reviewed. This is just some helpers to load the data.

    private const string DataFileName = @"data.json";

    /// <summary>
    /// This endpoint is created so that you can easily populate your data.
    /// By doing it like this, we simulating the user to call the CreateOrUpdateCoupon endpoint.
    /// You can do it any other way you like. We did it like this so that you are not forced in any direction on how you will store your data.
    /// If you leave it like this, make sure you run this endpoint every time you start up though.
    /// </summary>
    [HttpGet("Test/[action]")]
    public async Task Populate()
    {
        var data = await System.IO.File.ReadAllTextAsync(DataFileName);
        var coupons = JsonSerializer.Deserialize<List<Coupon>>(data);

        var httpClient = new HttpClient();
        foreach (var coupon in coupons)
        {
            var url = Url.Action(nameof(CreateOrUpdateCoupon), "Coupons", new { id = coupon.Id }, HttpContext.Request.Scheme,
                HttpContext.Request.Host.Value);
            var body = new StringContent(JsonSerializer.Serialize(coupon), Encoding.UTF8,
                MediaTypeNames.Application.Json);

            await httpClient.PutAsync(url, body);
        }
    }

    #endregion
}