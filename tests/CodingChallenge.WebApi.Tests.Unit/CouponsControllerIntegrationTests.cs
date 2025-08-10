using System.Net;
using System.Net.Http.Json;
using CodingChallenge.WebApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace CodingChallenge.WebApi.Tests.Unit;

public class CouponsControllerIntegrationTests : IClassFixture<WebApplicationFactory<CodingChallenge.WebApi.Program>>
{
    private readonly WebApplicationFactory<CodingChallenge.WebApi.Program> _factory;

    public CouponsControllerIntegrationTests(WebApplicationFactory<CodingChallenge.WebApi.Program> factory)
    {
        _factory = factory.WithWebHostBuilder(_ => { });
    }

    [Fact]
    public async Task Put_Then_GetById_Works()
    {
        var client = _factory.CreateClient();
        var newCoupon = CouponTestFactory.Create();
        var putResponse = await client.PutAsJsonAsync($"/Coupons/{newCoupon.Id}", newCoupon);
        putResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var getByIdResponse = await client.GetAsync($"/Coupons/{newCoupon.Id}");
        getByIdResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var couponPayload = await getByIdResponse.Content.ReadFromJsonAsync<Coupon>();
        couponPayload!.Id.ShouldBe(newCoupon.Id);
    }

    [Fact]
    public async Task GetByCode_NotFound_WhenMissing()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Coupons?couponCode=NOPE");
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Put_BadRequest_OnIdMismatch()
    {
        var client = _factory.CreateClient();
        var coupon = CouponTestFactory.Create();
        var response = await client.PutAsJsonAsync($"/Coupons/{Guid.NewGuid()}", coupon);
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}