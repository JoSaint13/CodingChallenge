# Copilot Instructions for CodingChallenge

## Project Overview
This is an ASP.NET Core 9.0 Web API for a coupon management system. The API handles coupon creation, retrieval, and usage tracking with support for limited-use coupons in a distributed environment.

## Architecture & Key Components

### Core Models
- `Coupon` record: Immutable data structure with Id, Name, Description, CouponCode, Price, MaxUsages, Usages, and ProductCodes
- `CouponEntity` class: EF entity with optimistic concurrency support via `[Timestamp]` RowVersion
- Product codes and coupon codes are **case-insensitive** throughout the system
- MaxUsages=0 means unlimited usage; Usages can only increment/decrement by 1

### Layered Architecture
```
Controllers/ (API Layer)
├── CouponsController - HTTP endpoints with ServiceResult pattern matching
Services/ (Business Layer)
├── ICouponService/CouponService - Business logic with validation
├── ICouponRepository/CouponRepository - EF-based data access with optimistic concurrency
└── ServiceResult<T> - Functional result pattern with Match<TResult>
Data/ (Persistence Layer)
├── CouponDbContext - Entity Framework DbContext with InMemory provider
└── CouponEntity - EF entity with RowVersion for optimistic concurrency
```

### Entity Framework with Optimistic Concurrency
- `CouponRepository` uses Entity Framework InMemory database for testing and development
- **Optimistic Concurrency**: `CouponEntity.RowVersion` property with `[Timestamp]` attribute
- **Retry Logic**: IncrementUsageAsync/DecrementUsageAsync implement 3-retry strategy on concurrency conflicts
- **Case-Insensitive Queries**: `EF.Functions.Like()` for coupon code comparisons
- **DbContext Lifecycle**: Scoped registration for proper EF change tracking

### API Endpoints (DO NOT MODIFY CONTRACTS)
- `GET /coupons?couponCode={code}` - Retrieve coupon by code
- `GET /coupons/{id}` - Retrieve coupon by ID
- `PUT /coupons/{id}` - Create or update coupon
- `GET /coupons/Test/Populate` - Test helper to load data from `data.json`

## Modern C# Patterns Used

### Primary Constructors & Records
```csharp
public class CouponService(ICouponRepository repository) : ICouponService
public record Coupon(Guid Id, string Name, string Description, string CouponCode, decimal Price, int MaxUsages, int Usages, string[] ProductCodes);
```

### Functional Result Handling
```csharp
// ServiceResult with pattern matching
return result.Match<ActionResult<Coupon>>(
    onSuccess: data => Ok(data),
    onError: (error, statusCode) => StatusCode(statusCode, new { error }));
```

### Advanced Pattern Matching with Guards
```csharp
return coupon switch
{
    null => ServiceResult<Coupon>.ErrorResult("Coupon cannot be null", 400),
    { CouponCode: null or "" } => ServiceResult<Coupon>.ErrorResult("Coupon code cannot be empty", 400),
    { MaxUsages: > 0 } when coupon.Usages > coupon.MaxUsages => ServiceResult<Coupon>.ErrorResult("Usages cannot exceed MaxUsages", 400),
    _ => ValidateProductCodes(coupon)
};
```

### Entity Framework & Optimistic Concurrency Patterns
```csharp
// Optimistic concurrency with retry logic
const int maxRetries = 3;
var retryCount = 0;
while (retryCount < maxRetries)
{
    try
    {
        entity.Usages++;
        await context.SaveChangesAsync();
        return true;
    }
    catch (DbUpdateConcurrencyException)
    {
        retryCount++;
        context.ChangeTracker.Clear();
        if (retryCount >= maxRetries) return false;
        await Task.Delay(10 * retryCount);
    }
}
```

### Collection Expressions & LINQ Optimization
```csharp
var coupons = [.. productCodes]; // Collection expressions
var duplicateCode = coupon.ProductCodes
    .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
    .Where(g => g.Count() > 1)
    .Select(g => g.Key)
    .FirstOrDefault();
```

## Testing Conventions

### Test Framework Stack
- **xUnit** with `[Theory]`, `[MemberData]`, `[ClassData]` for data-driven tests
- **NSubstitute** for clean mocking syntax: `mockRepo.Received(1).GetAll()`
- **Shouldly** for expressive assertions: `result.ShouldBe(expectedValue)`

### Data-Driven Test Patterns
```csharp
[Theory]
[MemberData(nameof(BasicScenarioTestData))]
public void TestMethod(IEnumerable<Coupon> coupons, int expectedCount, string scenario)
{
    // Test data includes scenario description for xUnit output
    scenario.ShouldNotBeNullOrEmpty("Test scenario should be documented");
}

public static IEnumerable<object[]> BasicScenarioTestData()
{
    yield return [testData, expectedResult, "Descriptive scenario name"];
}
```

### Entity Framework Testing Patterns
```csharp
// Repository tests with unique InMemory database per test
public CouponRepositoryEfTests()
{
    var options = new DbContextOptionsBuilder<CouponDbContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;
    _context = new CouponDbContext(options);
    _repository = new CouponRepository(_context);
}

// Testing optimistic concurrency scenarios
[Fact]
public async Task ConcurrentIncrementUsage_OptimisticConcurrency_HandledCorrectly()
{
    var tasks = Enumerable.Range(0, 10).Select(_ => repository.IncrementUsageAsync(couponId));
    var results = await Task.WhenAll(tasks);
    successCount.ShouldBeGreaterThan(0); // Some operations succeed despite conflicts
}
```

### Performance Testing Approach
```csharp
[Theory]
[ClassData(typeof(PerformanceTestData))]
public void PerformanceTest(int itemCount, int maxTimeMs, string description)
{
    var stopwatch = Stopwatch.StartNew();
    // Act
    stopwatch.Stop();
    stopwatch.ElapsedMilliseconds.ShouldBeLessThan(maxTimeMs);
}
```

## Critical Development Rules

### Case Sensitivity Requirements
- All coupon code comparisons: `StringComparer.OrdinalIgnoreCase`
- All product code comparisons: `StringComparer.OrdinalIgnoreCase`
- Repository uses case-insensitive dictionaries throughout

### Concurrency & Thread Safety
- **Optimistic Concurrency**: Entity Framework RowVersion prevents concurrent data conflicts
- **Retry Strategy**: Automatic 3-retry pattern with exponential backoff on concurrency exceptions
- **DbUpdateConcurrencyException**: Proper handling for race conditions during usage updates
- Service scales horizontally - EF InMemory provides process-level consistency

### TODO Challenge Pattern
```csharp
// TODO-001: Challenge: [Original challenge description]
// Answer: [Your explanation of the problem and solution]
[Your implementation]
```

## Performance Optimization
- `PerformanceChallenge.cs`: Optimized from O(n²) to O(n) using LINQ GroupBy and frequency maps
- Replace nested loops with HashSet/Dictionary O(1) lookups
- Use modern LINQ chains instead of imperative loops where possible

## Development Workflow

### Build & Run
```bash
cd src/CodingChallenge.WebApi && dotnet run  # Starts on https://localhost:7071
cd tests/CodingChallenge.WebApi.Tests.Unit && dotnet test  # Run all tests
# Or from root: dotnet test  # Run all tests from solution root
```

### Data Population
1. Start application: `dotnet run`
2. Hit `GET /coupons/Test/Populate` to load 10,000+ test coupons from `data.json`
3. Swagger UI available at `/swagger` for API exploration

### Dependency Injection Setup
```csharp
// Program.cs - Service registration
builder.Services.AddDbContext<CouponDbContext>(options =>
    options.UseInMemoryDatabase("CouponDatabase"));
builder.Services.AddScoped<ICouponRepository, CouponRepository>(); // Scoped for EF change tracking
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<IPerformanceChallengeRepository, PerformanceChallengeRepository>();
```

## Integration Context
Service integrates with:
- **API Gateway** (exposes coupons to frontend)
- **Email Service** (creates coupons for campaigns)
- **Order Service** (updates usage counts)
- **Pricing Service** (validates and applies coupons)

The service only handles coupon CRUD and usage tracking - pricing logic is external.
