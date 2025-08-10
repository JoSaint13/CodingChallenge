using System.ComponentModel.DataAnnotations;

namespace CodingChallenge.WebApi.Models;

/// <summary>
/// Entity Framework entity for Coupon with optimistic concurrency support
/// </summary>
public class CouponEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CouponCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int MaxUsages { get; set; }
    public int Usages { get; set; }
    public string ProductCodesJson { get; set; } = string.Empty; // Store as JSON string

    /// <summary>
    /// Concurrency token for optimistic locking
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    /// <summary>
    /// Convert to immutable Coupon record
    /// </summary>
    public Coupon ToCoupon()
    {
        var productCodes = string.IsNullOrEmpty(ProductCodesJson)
            ? Array.Empty<string>()
            : System.Text.Json.JsonSerializer.Deserialize<string[]>(ProductCodesJson) ?? Array.Empty<string>();

        return new Coupon(Id, Name, Description, CouponCode, Price, MaxUsages, Usages, productCodes);
    }

    /// <summary>
    /// Create from immutable Coupon record
    /// </summary>
    public static CouponEntity FromCoupon(Coupon coupon)
    {
        return new CouponEntity
        {
            Id = coupon.Id,
            Name = coupon.Name,
            Description = coupon.Description,
            CouponCode = coupon.CouponCode,
            Price = coupon.Price,
            MaxUsages = coupon.MaxUsages,
            Usages = coupon.Usages,
            ProductCodesJson = System.Text.Json.JsonSerializer.Serialize(coupon.ProductCodes)
        };
    }

    /// <summary>
    /// Update entity from coupon record while preserving RowVersion
    /// </summary>
    public void UpdateFromCoupon(Coupon coupon)
    {
        Name = coupon.Name;
        Description = coupon.Description;
        CouponCode = coupon.CouponCode;
        Price = coupon.Price;
        MaxUsages = coupon.MaxUsages;
        Usages = coupon.Usages;
        ProductCodesJson = System.Text.Json.JsonSerializer.Serialize(coupon.ProductCodes);
        // RowVersion is managed by EF and should not be updated manually
    }
}
