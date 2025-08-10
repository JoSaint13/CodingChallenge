using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Tests.Unit;

internal static class CouponTestFactory
{
    public static Coupon Create(
        Guid? id = null,
        string code = "CODE",
        int usages = 0,
        int max = 0,
        string name = "n",
        string desc = "d",
        decimal price = 10m,
        params string[] productCodes)
    {
        productCodes = productCodes.Length == 0 ? new[] { "PC" } : productCodes;
        return new(id ?? Guid.NewGuid(), name, desc, code, price, max, usages, productCodes);
    }
}