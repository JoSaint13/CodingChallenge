using Microsoft.EntityFrameworkCore;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Data;

/// <summary>
/// Entity Framework DbContext for Coupon management with optimistic concurrency
/// </summary>
public class CouponDbContext : DbContext
{
    public CouponDbContext(DbContextOptions<CouponDbContext> options) : base(options)
    {
    }

    public DbSet<CouponEntity> Coupons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CouponEntity>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique index on CouponCode (case-insensitive)
            entity.HasIndex(e => e.CouponCode)
                  .IsUnique();

            // Configure properties
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.Description)
                  .IsRequired()
                  .HasMaxLength(1000);

            entity.Property(e => e.CouponCode)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(e => e.Price)
                  .HasPrecision(18, 2);

            entity.Property(e => e.ProductCodesJson)
                  .IsRequired();

            // Optimistic concurrency - RowVersion is automatically configured by [Timestamp] attribute
            entity.Property(e => e.RowVersion)
                  .IsRowVersion()
                  .IsConcurrencyToken();
        });
    }
}
