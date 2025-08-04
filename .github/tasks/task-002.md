# Task 002: Core Infrastructure Implementation (Phase 1 Detailed)

## Overview
This task focuses on implementing the foundational infrastructure required for the coupon management system. This is the first concrete implementation phase that will enable all subsequent features.

## Prerequisites
- Review `README.md` functional and technical requirements
- Understand existing code structure in `Controllers/CouponsController.cs`
- Analyze `data.json` structure (10,000+ test coupons)

## Phase 1 Detailed Implementation Steps

### Step 1.1: Create Core Repository Interface
**File**: `src/CodingChallenge.WebApi/Services/ICouponRepository.cs`

```csharp
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public interface ICouponRepository
{
    // Core CRUD operations
    Task<Coupon?> GetByIdAsync(Guid id);
    Task<Coupon?> GetByCouponCodeAsync(string couponCode);
    Task<IEnumerable<Coupon>> GetAllAsync();
    Task<bool> CreateAsync(Coupon coupon);
    Task<bool> UpdateAsync(Coupon coupon);
    Task<bool> DeleteAsync(Guid id);

    // Usage tracking operations
    Task<bool> IncrementUsageAsync(Guid id);
    Task<bool> DecrementUsageAsync(Guid id);
    Task<bool> CanUseAsync(Guid id);

    // Utility operations
    Task<bool> ExistsAsync(string couponCode);
    Task<int> GetUsageCountAsync(Guid id);
}
```

**Key Requirements**:
- All methods async for future database compatibility
- Case-insensitive coupon code operations
- Thread-safe usage operations
- Return types indicate success/failure for updates

### Step 1.2: Implement Thread-Safe Repository
**File**: `src/CodingChallenge.WebApi/Services/CouponRepository.cs`

```csharp
using System.Collections.Concurrent;
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public class CouponRepository : ICouponRepository
{
    private readonly ConcurrentDictionary<Guid, Coupon> _couponsById;
    private readonly ConcurrentDictionary<string, Guid> _couponsByCode;
    private readonly Dictionary<Guid, object> _usageLocks;
    private readonly object _lockObject = new();

    public CouponRepository()
    {
        _couponsById = new ConcurrentDictionary<Guid, Coupon>();
        _couponsByCode = new ConcurrentDictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        _usageLocks = new Dictionary<Guid, object>();
    }

    // Implementation details for each interface method
    // Focus on:
    // - StringComparer.OrdinalIgnoreCase for coupon codes
    // - Lock-based atomic usage operations
    // - Immutable record updates (with expressions)
}
```

**Critical Implementation Points**:
1. **Case-Insensitive Operations**: Use `StringComparer.OrdinalIgnoreCase` for all coupon code comparisons
2. **Thread Safety**: Use `ConcurrentDictionary` + per-coupon locks for usage operations
3. **Immutable Updates**: Leverage record `with` expressions for updates
4. **Atomic Usage Operations**: Lock individual coupons during usage changes

### Step 1.3: Create Business Logic Service
**File**: `src/CodingChallenge.WebApi/Services/ICouponService.cs`

```csharp
using CodingChallenge.WebApi.Models;

namespace CodingChallenge.WebApi.Services;

public interface ICouponService
{
    Task<ServiceResult<Coupon>> GetByIdAsync(Guid id);
    Task<ServiceResult<Coupon>> GetByCouponCodeAsync(string couponCode);
    Task<ServiceResult<Coupon>> CreateOrUpdateAsync(Guid id, Coupon coupon);
    Task<ServiceResult<bool>> UseCouponAsync(Guid id);
    Task<ServiceResult<bool>> ValidateUsageAsync(Guid id);
}

public record ServiceResult<T>(bool Success, T? Data, string? ErrorMessage, int StatusCode);
```

**File**: `src/CodingChallenge.WebApi/Services/CouponService.cs`

```csharp
public class CouponService : ICouponService
{
    private readonly ICouponRepository _repository;

    public CouponService(ICouponRepository repository)
    {
        _repository = repository;
    }

    // Implement business logic:
    // - Validation rules (MaxUsages vs Usages)
    // - Error handling with proper HTTP status codes
    // - Case-insensitive product code operations
}
```

**Business Logic Requirements**:
1. **Usage Validation**: Prevent usage when `Usages >= MaxUsages` (unless MaxUsages = 0)
2. **Coupon Code Uniqueness**: Prevent duplicate coupon codes on creation
3. **Product Code Handling**: Case-insensitive matching throughout
4. **Error Mapping**: Convert repository failures to appropriate HTTP status codes

### Step 1.4: Configure Dependency Injection
**File**: `src/CodingChallenge.WebApi/Program.cs`

```csharp
// Add before var app = builder.Build();
builder.Services.AddSingleton<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<ICouponService, CouponService>();

// Register PerformanceChallenge dependencies
builder.Services.AddScoped<IPerformanceChallengeRepository, PerformanceChallengeRepository>();
builder.Services.AddScoped<PerformanceChallenge>();
```

**DI Strategy**:
- `ICouponRepository`: **Singleton** - Maintains in-memory data consistency across requests
- `ICouponService`: **Scoped** - Business logic per request
- Performance services: **Scoped** - Per-request instances

### Step 1.5: Update Controller Implementation
**File**: `src/CodingChallenge.WebApi/Controllers/CouponsController.cs`

**Current Issues**:
```csharp
// Current stub implementation
public async Task<ActionResult<Coupon>> GetCouponByCouponCode(string couponCode)
{
    return Ok(new Coupon(Guid.NewGuid(), "Name", "Description", couponCode, 10.1m, 1, 1, new[] { "AA", "BB" }));
}
```

**Target Implementation**:
```csharp
private readonly ICouponService _couponService;

public CouponsController(ICouponService couponService)
{
    _couponService = couponService;
}

[HttpGet]
public async Task<ActionResult<Coupon>> GetCouponByCouponCode(string couponCode)
{
    var result = await _couponService.GetByCouponCodeAsync(couponCode);
    if (!result.Success)
    {
        return StatusCode(result.StatusCode, result.ErrorMessage);
    }
    return Ok(result.Data);
}
```

## Implementation Checklist

### Repository Layer
- [ ] Create `ICouponRepository` interface with all required methods
- [ ] Implement `CouponRepository` with `ConcurrentDictionary` storage
- [ ] Add case-insensitive coupon code lookups
- [ ] Implement atomic usage increment/decrement with locks
- [ ] Add validation for usage limits in repository methods

### Service Layer
- [ ] Create `ICouponService` interface with business operations
- [ ] Implement `CouponService` with validation logic
- [ ] Add `ServiceResult<T>` pattern for error handling
- [ ] Implement proper HTTP status code mapping
- [ ] Add comprehensive input validation

### Controller Updates
- [ ] Inject `ICouponService` into `CouponsController`
- [ ] Replace all stub implementations with service calls
- [ ] Add proper error handling and status codes
- [ ] Maintain existing API contracts (no signature changes)
- [ ] Update `Populate` method to use new repository

### Configuration
- [ ] Register services in DI container with proper lifetimes
- [ ] Ensure singleton repository for data consistency
- [ ] Configure case-insensitive string comparisons globally

## Testing Strategy

### Unit Test Scenarios
1. **Repository Tests**:
   - Case-insensitive coupon code retrieval
   - Concurrent usage operations
   - Data consistency across operations

2. **Service Tests**:
   - Business rule validation
   - Error handling scenarios
   - Edge cases (unlimited usage, boundary conditions)

3. **Controller Tests**:
   - HTTP status code correctness
   - Request/response contract compliance
   - Error response formats

## Expected Outcomes
After completing this phase:
- All API endpoints return real data instead of hardcoded responses
- Case-insensitive operations work throughout the system
- Thread-safe operations support concurrent access
- Proper error handling with appropriate HTTP status codes
- Foundation ready for performance optimization and advanced features

## Next Phase Preparation
This phase prepares for:
- **Phase 2**: API security middleware implementation
- **Phase 3**: Advanced concurrency control for distributed scenarios
- **Phase 4**: Performance challenge optimization
- **Phase 5**: Comprehensive testing suite

## Time Estimate
**Total**: 4-6 hours
- Repository implementation: 2-3 hours
- Service layer: 1-2 hours
- Controller updates: 1 hour
- Testing & validation: 1 hour
