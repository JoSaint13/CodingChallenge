namespace CodingChallenge.WebApi.Domain.Entities;

public class CouponEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string CouponCode { get; private set; }
    public decimal Price { get; private set; }
    public int MaxUsages { get; private set; }
    public int Usages { get; private set; }
    public HashSet<string> ProductCodes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private CouponEntity() { }

    public CouponEntity(
        Guid id,
        string name,
        string description,
        string couponCode,
        decimal price,
        int maxUsages,
        int usages,
        IEnumerable<string> productCodes)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Coupon ID cannot be empty", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        if (string.IsNullOrWhiteSpace(couponCode))
            throw new ArgumentException("Coupon code cannot be null or empty", nameof(couponCode));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));
        if (maxUsages < 0)
            throw new ArgumentException("Max usages cannot be negative", nameof(maxUsages));
        if (usages < 0)
            throw new ArgumentException("Usages cannot be negative", nameof(usages));
        if (maxUsages > 0 && usages > maxUsages)
            throw new ArgumentException("Usages cannot exceed max usages", nameof(usages));
        if (productCodes == null || !productCodes.Any())
            throw new ArgumentException("At least one product code is required", nameof(productCodes));

        Id = id;
        Name = name;
        Description = description ?? string.Empty;
        CouponCode = couponCode.ToUpperInvariant();
        Price = price;
        MaxUsages = maxUsages;
        Usages = usages;
        ProductCodes = new HashSet<string>(productCodes.Select(pc => pc.ToUpperInvariant()), StringComparer.OrdinalIgnoreCase);
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanBeUsed()
    {
        return MaxUsages == 0 || Usages < MaxUsages;
    }

    public bool IsApplicableToProduct(string productCode)
    {
        if (string.IsNullOrWhiteSpace(productCode))
            return false;
        
        return ProductCodes.Contains(productCode.ToUpperInvariant());
    }

    public void IncrementUsage()
    {
        if (!CanBeUsed())
            throw new InvalidOperationException($"Coupon {CouponCode} has reached its maximum usage limit");
        
        Usages++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DecrementUsage()
    {
        if (Usages <= 0)
            throw new InvalidOperationException($"Coupon {CouponCode} usage count cannot be less than 0");
        
        Usages--;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string description, decimal price, int maxUsages, IEnumerable<string> productCodes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));
        if (maxUsages < 0)
            throw new ArgumentException("Max usages cannot be negative", nameof(maxUsages));
        if (maxUsages > 0 && Usages > maxUsages)
            throw new ArgumentException("Cannot set max usages lower than current usage count", nameof(maxUsages));
        if (productCodes == null || !productCodes.Any())
            throw new ArgumentException("At least one product code is required", nameof(productCodes));

        Name = name;
        Description = description ?? string.Empty;
        Price = price;
        MaxUsages = maxUsages;
        ProductCodes = new HashSet<string>(productCodes.Select(pc => pc.ToUpperInvariant()), StringComparer.OrdinalIgnoreCase);
        UpdatedAt = DateTime.UtcNow;
    }
}