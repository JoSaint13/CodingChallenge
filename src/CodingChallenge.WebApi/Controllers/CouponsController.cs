using System.Net.Mime;
using System.Text;
using System.Text.Json;
using CodingChallenge.WebApi.Application.UseCases;
using CodingChallenge.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CouponsController : ControllerBase
{
    private readonly GetCouponByCode _getByCode;
    private readonly GetCouponById _getById;
    private readonly UpsertCoupon _upsert;

    public CouponsController(GetCouponByCode getByCode, GetCouponById getById, UpsertCoupon upsert)
    {
        _getByCode = getByCode;
        _getById = getById;
        _upsert = upsert;
    }
    [HttpGet]
    public async Task<ActionResult<Coupon>> GetCouponByCouponCode([FromQuery] string couponCode)
    {
        var result = await _getByCode.ExecuteAsync(couponCode, HttpContext.RequestAborted);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Coupon>> GetCoupon(Guid id)
    {
        var result = await _getById.ExecuteAsync(id, HttpContext.RequestAborted);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> CreateOrUpdateCoupon(Guid id, [FromBody] Coupon request)
    {
        if (id != request.Id)
        {
            return BadRequest(Problem(title: "Id mismatch", detail: "Route id must match body Id."));
        }

        var result = await _upsert.ExecuteAsync(request, HttpContext.RequestAborted);
        return result switch
        {
            UpsertCoupon.Result.Ok => Ok(),
            UpsertCoupon.Result.Created => Ok(),
            UpsertCoupon.Result.Conflict => Conflict(Problem(title: "Conflict", detail: "CouponCode must be unique and immutable.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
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
        var coupons = JsonSerializer.Deserialize<List<Coupon>>(data) ?? new List<Coupon>();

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