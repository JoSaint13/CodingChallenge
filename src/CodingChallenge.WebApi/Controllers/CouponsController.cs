using System.Net.Mime;
using System.Text;
using System.Text.Json;
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CouponsController(ICouponService couponService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Coupon>> GetCouponByCouponCode(string couponCode)
    {
        var result = await couponService.GetByCouponCodeAsync(couponCode);

        return result.Match<ActionResult<Coupon>>(
            onSuccess: data => Ok(data),
            onError: (error, statusCode) => StatusCode(statusCode, new { error }));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Coupon>> GetCoupon(Guid id)
    {
        var result = await couponService.GetByIdAsync(id);

        return result.Match<ActionResult<Coupon>>(
            onSuccess: data => Ok(data),
            onError: (error, statusCode) => StatusCode(statusCode, new { error }));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> CreateOrUpdateCoupon(Guid id, [FromBody] Coupon request)
    {
        var result = await couponService.CreateOrUpdateAsync(id, request);

        return result.Match<ActionResult>(
            onSuccess: data => StatusCode(result.StatusCode, data),
            onError: (error, statusCode) => StatusCode(statusCode, new { error }));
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

        if (coupons == null)
        {
            return;
        }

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