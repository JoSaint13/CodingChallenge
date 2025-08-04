# Task 005: Comprehensive Testing Strategy (Phase 5 Detailed)

## Overview
This task implements a complete testing suite covering unit tests, integration tests, and performance validation. It addresses TODO-002 continuation and ensures production-ready code quality.

## Prerequisites
- Complete Task 002 (Core Infrastructure)
- Complete Task 003 (Performance Optimization)
- Complete Task 004 (API Security)
- Understand testing patterns in `CodingChallenge.WebApi.Tests.Unit` project

## Current Testing State Analysis

### Existing Test Project Structure:
```
CodingChallenge.WebApi.Tests.Unit/
├── CodingChallenge.WebApi.Tests.Unit.csproj
├── PerformanceChallengeTests.cs (partially implemented in Task 003)
├── Usings.cs
```

### Required Test Coverage:
1. **Repository Layer**: Data consistency, thread safety, case-insensitive operations
2. **Service Layer**: Business logic validation, error handling
3. **Controller Layer**: HTTP contracts, status codes, authentication
4. **Performance Tests**: Algorithm optimization validation
5. **Integration Tests**: End-to-end API functionality

## Detailed Testing Implementation

### Step 5.1: Enhance Test Project Configuration
**File**: `CodingChallenge.WebApi.Tests.Unit/CodingChallenge.WebApi.Tests.Unit.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.1" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.3" />
    <PackageReference Include="coverlet.collector" Version="6.0.0" />
    <PackageReference Include="Moq" Version="4.20.69" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="7.0.13" />
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\src\CodingChallenge.WebApi\CodingChallenge.WebApi.csproj" />
  </ItemGroup>

</Project>
```

### Step 5.2: Repository Layer Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/Services/CouponRepositoryTests.cs`

```csharp
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;
using FluentAssertions;

namespace CodingChallenge.WebApi.Tests.Unit.Services;

public class CouponRepositoryTests
{
    [Fact]
    public async Task CreateAsync_ValidCoupon_ReturnsTrue()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon();

        // Act
        var result = await repository.CreateAsync(coupon);

        // Assert
        result.Should().BeTrue();

        var retrieved = await repository.GetByIdAsync(coupon.Id);
        retrieved.Should().NotBeNull();
        retrieved.Should().BeEquivalentTo(coupon);
    }

    [Fact]
    public async Task GetByCouponCodeAsync_CaseInsensitive_ReturnsCorrectCoupon()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon("TEST123");
        await repository.CreateAsync(coupon);

        // Act & Assert - Test various case combinations
        var result1 = await repository.GetByCouponCodeAsync("TEST123");
        var result2 = await repository.GetByCouponCodeAsync("test123");
        var result3 = await repository.GetByCouponCodeAsync("Test123");
        var result4 = await repository.GetByCouponCodeAsync("tEsT123");

        // All should return the same coupon
        result1.Should().NotBeNull();
        result2.Should().BeEquivalentTo(result1);
        result3.Should().BeEquivalentTo(result1);
        result4.Should().BeEquivalentTo(result1);
    }

    [Fact]
    public async Task IncrementUsageAsync_ValidCoupon_IncrementsUsage()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon(usages: 1, maxUsages: 5);
        await repository.CreateAsync(coupon);

        // Act
        var result = await repository.IncrementUsageAsync(coupon.Id);

        // Assert
        result.Should().BeTrue();

        var updated = await repository.GetByIdAsync(coupon.Id);
        updated!.Usages.Should().Be(2);
    }

    [Fact]
    public async Task IncrementUsageAsync_ExceedsMaxUsages_ReturnsFalse()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon(usages: 5, maxUsages: 5);
        await repository.CreateAsync(coupon);

        // Act
        var result = await repository.IncrementUsageAsync(coupon.Id);

        // Assert
        result.Should().BeFalse();

        var unchanged = await repository.GetByIdAsync(coupon.Id);
        unchanged!.Usages.Should().Be(5); // Should remain unchanged
    }

    [Fact]
    public async Task CanUseAsync_UnlimitedUsage_ReturnsTrue()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon(usages: 1000, maxUsages: 0); // MaxUsages = 0 means unlimited
        await repository.CreateAsync(coupon);

        // Act
        var result = await repository.CanUseAsync(coupon.Id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ConcurrentUsageOperations_ThreadSafe_MaintainsConsistency()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon(usages: 0, maxUsages: 100);
        await repository.CreateAsync(coupon);

        // Act - Simulate concurrent usage increments
        var tasks = Enumerable.Range(0, 50)
            .Select(_ => repository.IncrementUsageAsync(coupon.Id))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        // Assert
        var finalCoupon = await repository.GetByIdAsync(coupon.Id);
        finalCoupon!.Usages.Should().Be(results.Count(r => r)); // Only successful increments
        results.Count(r => r).Should().Be(50); // All should succeed within limit
    }

    [Fact]
    public async Task ExistsAsync_CaseInsensitive_ReturnsCorrectResult()
    {
        // Arrange
        var repository = new CouponRepository();
        var coupon = CreateTestCoupon("UniqueCode123");
        await repository.CreateAsync(coupon);

        // Act & Assert
        (await repository.ExistsAsync("UniqueCode123")).Should().BeTrue();
        (await repository.ExistsAsync("uniquecode123")).Should().BeTrue();
        (await repository.ExistsAsync("UNIQUECODE123")).Should().BeTrue();
        (await repository.ExistsAsync("NonExistentCode")).Should().BeFalse();
    }

    private static Coupon CreateTestCoupon(string couponCode = "TEST123", int usages = 0, int maxUsages = 5)
    {
        return new Coupon(
            Id: Guid.NewGuid(),
            Name: "Test Coupon",
            Description: "Test Description",
            CouponCode: couponCode,
            Price: 10.50m,
            MaxUsages: maxUsages,
            Usages: usages,
            ProductCodes: new[] { "PRODUCT1", "PRODUCT2" }
        );
    }
}
```

### Step 5.3: Service Layer Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/Services/CouponServiceTests.cs`

```csharp
using CodingChallenge.WebApi.Models;
using CodingChallenge.WebApi.Services;
using FluentAssertions;
using Moq;

namespace CodingChallenge.WebApi.Tests.Unit.Services;

public class CouponServiceTests
{
    private readonly Mock<ICouponRepository> _mockRepository;
    private readonly CouponService _service;

    public CouponServiceTests()
    {
        _mockRepository = new Mock<ICouponRepository>();
        _service = new CouponService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingCoupon_ReturnsSuccessResult()
    {
        // Arrange
        var coupon = CreateTestCoupon();
        _mockRepository.Setup(r => r.GetByIdAsync(coupon.Id))
                      .ReturnsAsync(coupon);

        // Act
        var result = await _service.GetByIdAsync(coupon.Id);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(coupon);
        result.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentCoupon_ReturnsNotFoundResult()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        _mockRepository.Setup(r => r.GetByIdAsync(nonExistentId))
                      .ReturnsAsync((Coupon?)null);

        // Act
        var result = await _service.GetByIdAsync(nonExistentId);

        // Assert
        result.Success.Should().BeFalse();
        result.Data.Should().BeNull();
        result.StatusCode.Should().Be(404);
        result.ErrorMessage.Should().Contain("not found");
    }

    [Fact]
    public async Task CreateOrUpdateAsync_NewCouponWithUniqueCode_ReturnsSuccessResult()
    {
        // Arrange
        var coupon = CreateTestCoupon();
        _mockRepository.Setup(r => r.ExistsAsync(coupon.CouponCode))
                      .ReturnsAsync(false);
        _mockRepository.Setup(r => r.CreateAsync(coupon))
                      .ReturnsAsync(true);

        // Act
        var result = await _service.CreateOrUpdateAsync(coupon.Id, coupon);

        // Assert
        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(201);
        _mockRepository.Verify(r => r.CreateAsync(coupon), Times.Once);
    }

    [Fact]
    public async Task CreateOrUpdateAsync_DuplicateCouponCode_ReturnsConflictResult()
    {
        // Arrange
        var coupon = CreateTestCoupon();
        _mockRepository.Setup(r => r.ExistsAsync(coupon.CouponCode))
                      .ReturnsAsync(true);

        // Act
        var result = await _service.CreateOrUpdateAsync(coupon.Id, coupon);

        // Assert
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(409);
        result.ErrorMessage.Should().Contain("already exists");
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Coupon>()), Times.Never);
    }

    [Fact]
    public async Task UseCouponAsync_ValidUsage_ReturnsSuccessResult()
    {
        // Arrange
        var couponId = Guid.NewGuid();
        _mockRepository.Setup(r => r.CanUseAsync(couponId))
                      .ReturnsAsync(true);
        _mockRepository.Setup(r => r.IncrementUsageAsync(couponId))
                      .ReturnsAsync(true);

        // Act
        var result = await _service.UseCouponAsync(couponId);

        // Assert
        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(200);
        _mockRepository.Verify(r => r.IncrementUsageAsync(couponId), Times.Once);
    }

    [Fact]
    public async Task UseCouponAsync_ExceededMaxUsages_ReturnsBadRequestResult()
    {
        // Arrange
        var couponId = Guid.NewGuid();
        _mockRepository.Setup(r => r.CanUseAsync(couponId))
                      .ReturnsAsync(false);

        // Act
        var result = await _service.UseCouponAsync(couponId);

        // Assert
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(400);
        result.ErrorMessage.Should().Contain("usage limit");
        _mockRepository.Verify(r => r.IncrementUsageAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Theory]
    [InlineData("", "Coupon code cannot be empty")]
    [InlineData(null, "Coupon code cannot be empty")]
    [InlineData("   ", "Coupon code cannot be empty")]
    public async Task CreateOrUpdateAsync_InvalidCouponCode_ReturnsBadRequestResult(string invalidCode, string expectedError)
    {
        // Arrange
        var coupon = CreateTestCoupon(couponCode: invalidCode);

        // Act
        var result = await _service.CreateOrUpdateAsync(coupon.Id, coupon);

        // Assert
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(400);
        result.ErrorMessage.Should().Contain("Coupon code");
    }

    [Fact]
    public async Task CreateOrUpdateAsync_NegativePrice_ReturnsBadRequestResult()
    {
        // Arrange
        var coupon = CreateTestCoupon(price: -10.50m);

        // Act
        var result = await _service.CreateOrUpdateAsync(coupon.Id, coupon);

        // Assert
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(400);
        result.ErrorMessage.Should().Contain("Price");
    }

    private static Coupon CreateTestCoupon(string couponCode = "TEST123", decimal price = 10.50m)
    {
        return new Coupon(
            Id: Guid.NewGuid(),
            Name: "Test Coupon",
            Description: "Test Description",
            CouponCode: couponCode,
            Price: price,
            MaxUsages: 5,
            Usages: 0,
            ProductCodes: new[] { "PRODUCT1", "PRODUCT2" }
        );
    }
}
```

### Step 5.4: Controller Integration Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/Controllers/CouponsControllerIntegrationTests.cs`

```csharp
using System.Net;
using System.Text;
using System.Text.Json;
using CodingChallenge.WebApi.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CodingChallenge.WebApi.Tests.Unit.Controllers;

public class CouponsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public CouponsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development"); // Bypass authentication
            builder.ConfigureServices(services =>
            {
                // Override any services for testing if needed
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetCoupon_ValidId_ReturnsOkWithCoupon()
    {
        // Arrange
        var coupon = await CreateTestCouponAsync();

        // Act
        var response = await _client.GetAsync($"/coupons/{coupon.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var returnedCoupon = JsonSerializer.Deserialize<Coupon>(content, GetJsonOptions());

        returnedCoupon.Should().NotBeNull();
        returnedCoupon!.Id.Should().Be(coupon.Id);
    }

    [Fact]
    public async Task GetCoupon_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/coupons/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCouponByCouponCode_CaseInsensitive_ReturnsCorrectCoupon()
    {
        // Arrange
        var coupon = await CreateTestCouponAsync("TestCode123");

        // Act
        var response1 = await _client.GetAsync("/coupons?couponCode=TestCode123");
        var response2 = await _client.GetAsync("/coupons?couponCode=testcode123");
        var response3 = await _client.GetAsync("/coupons?couponCode=TESTCODE123");

        // Assert
        response1.StatusCode.Should().Be(HttpStatusCode.OK);
        response2.StatusCode.Should().Be(HttpStatusCode.OK);
        response3.StatusCode.Should().Be(HttpStatusCode.OK);

        var content1 = await response1.Content.ReadAsStringAsync();
        var content2 = await response2.Content.ReadAsStringAsync();
        var content3 = await response3.Content.ReadAsStringAsync();

        var coupon1 = JsonSerializer.Deserialize<Coupon>(content1, GetJsonOptions());
        var coupon2 = JsonSerializer.Deserialize<Coupon>(content2, GetJsonOptions());
        var coupon3 = JsonSerializer.Deserialize<Coupon>(content3, GetJsonOptions());

        coupon1.Should().BeEquivalentTo(coupon2);
        coupon2.Should().BeEquivalentTo(coupon3);
    }

    [Fact]
    public async Task CreateOrUpdateCoupon_ValidCoupon_ReturnsCreated()
    {
        // Arrange
        var coupon = CreateTestCoupon();
        var json = JsonSerializer.Serialize(coupon, GetJsonOptions());
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PutAsync($"/coupons/{coupon.Id}", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateOrUpdateCoupon_DuplicateCouponCode_ReturnsConflict()
    {
        // Arrange
        var existingCoupon = await CreateTestCouponAsync("DuplicateCode");
        var newCoupon = CreateTestCoupon("DuplicateCode");

        var json = JsonSerializer.Serialize(newCoupon, GetJsonOptions());
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PutAsync($"/coupons/{newCoupon.Id}", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task PopulateEndpoint_LoadsDataSuccessfully()
    {
        // Act
        var response = await _client.GetAsync("/coupons/Test/Populate");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify data was loaded by checking if we can retrieve coupons
        var allCouponsResponse = await _client.GetAsync("/coupons");
        allCouponsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ApiAuthentication_MissingApiKey_ReturnsUnauthorized()
    {
        // Arrange - Create client without development environment
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production"); // Enable authentication
        }).CreateClient();

        // Act
        var response = await client.GetAsync("/coupons");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ApiAuthentication_ValidApiKey_ReturnsSuccess()
    {
        // Arrange - Create client with authentication enabled
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production"); // Enable authentication
        }).CreateClient();

        client.DefaultRequestHeaders.Add("X-API-KEY", "coupon-service-key-prod");

        // Act
        var response = await client.GetAsync("/coupons");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task<Coupon> CreateTestCouponAsync(string couponCode = null)
    {
        var coupon = CreateTestCoupon(couponCode);
        var json = JsonSerializer.Serialize(coupon, GetJsonOptions());
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PutAsync($"/coupons/{coupon.Id}", content);
        response.EnsureSuccessStatusCode();

        return coupon;
    }

    private static Coupon CreateTestCoupon(string couponCode = null)
    {
        return new Coupon(
            Id: Guid.NewGuid(),
            Name: "Test Coupon",
            Description: "Test Description",
            CouponCode: couponCode ?? $"TEST{Guid.NewGuid():N}",
            Price: 10.50m,
            MaxUsages: 5,
            Usages: 0,
            ProductCodes: new[] { "PRODUCT1", "PRODUCT2" }
        );
    }

    private static JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }
}
```

### Step 5.5: Performance Validation Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/Performance/PerformanceValidationTests.cs`

```csharp
using System.Diagnostics;
using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Models;
using FluentAssertions;
using Moq;

namespace CodingChallenge.WebApi.Tests.Unit.Performance;

public class PerformanceValidationTests
{
    [Fact]
    public void OptimizedAlgorithm_LargeDataset_CompletesWithinTimeLimit()
    {
        // Arrange - Create large dataset similar to data.json
        var coupons = GenerateLargeTestDataset(10000);
        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);

        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var stopwatch = Stopwatch.StartNew();
        var result = challenge.CountCouponsWithUniqueProductCodes();
        stopwatch.Stop();

        // Assert
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000,
            $"Algorithm took {stopwatch.ElapsedMilliseconds}ms for 10,000 coupons");
        result.Should().BeGreaterThan(0, "Should find some coupons with unique products");
    }

    [Theory]
    [InlineData(100)]
    [InlineData(1000)]
    [InlineData(5000)]
    public void PerformanceScaling_IncreasingDatasetSize_ScalesLinearly(int datasetSize)
    {
        // Arrange
        var coupons = GenerateLargeTestDataset(datasetSize);
        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);

        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var stopwatch = Stopwatch.StartNew();
        challenge.CountCouponsWithUniqueProductCodes();
        stopwatch.Stop();

        // Assert - Should scale linearly, not quadratically
        var expectedMaxTime = datasetSize * 0.01; // 0.01ms per coupon (very generous)
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(expectedMaxTime,
            $"Performance should scale linearly: {datasetSize} coupons took {stopwatch.ElapsedMilliseconds}ms");
    }

    [Fact]
    public void AlgorithmCorrectness_ComplexScenario_MatchesExpectedResult()
    {
        // Arrange - Known scenario with predictable result
        var coupons = new List<Coupon>
        {
            // Group 1: PC1 unique to Coupon1, PC2 shared
            new(Guid.NewGuid(), "C1", "Test", "CODE1", 10m, 0, 0, new[] { "PC1", "PC2" }),
            new(Guid.NewGuid(), "C2", "Test", "CODE2", 10m, 0, 0, new[] { "PC2", "PC3" }),

            // Group 2: PC4 unique to Coupon3
            new(Guid.NewGuid(), "C3", "Test", "CODE3", 10m, 0, 0, new[] { "PC4", "PC5" }),
            new(Guid.NewGuid(), "C4", "Test", "CODE4", 10m, 0, 0, new[] { "PC5", "PC6" }),

            // Group 3: No unique products (all shared)
            new(Guid.NewGuid(), "C5", "Test", "CODE5", 10m, 0, 0, new[] { "PC7", "PC8" }),
            new(Guid.NewGuid(), "C6", "Test", "CODE6", 10m, 0, 0, new[] { "PC7", "PC8" })
        };

        var mockRepo = new Mock<IPerformanceChallengeRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(coupons);

        var challenge = new PerformanceChallenge(mockRepo.Object);

        // Act
        var result = challenge.CountCouponsWithUniqueProductCodes();

        // Assert - Should find 3 coupons with unique products: C1(PC1), C3(PC4), C4(PC6)
        result.Should().Be(3);
    }

    private static List<Coupon> GenerateLargeTestDataset(int size)
    {
        var random = new Random(42); // Fixed seed for reproducible tests
        var coupons = new List<Coupon>(size);

        for (int i = 0; i < size; i++)
        {
            var productCodes = new List<string>();

            // Add some unique products per coupon
            productCodes.Add($"UNIQUE_{i}");

            // Add some shared products (creates overlap)
            var sharedProductCount = random.Next(1, 3);
            for (int j = 0; j < sharedProductCount; j++)
            {
                var sharedIndex = random.Next(size / 10); // Share among 10% of coupons
                productCodes.Add($"SHARED_{sharedIndex}");
            }

            coupons.Add(new Coupon(
                Id: Guid.NewGuid(),
                Name: $"Coupon {i}",
                Description: $"Description {i}",
                CouponCode: $"CODE{i:D6}",
                Price: (decimal)(random.NextDouble() * 50 + 5), // $5-55
                MaxUsages: random.Next(0, 10), // 0 = unlimited, 1-9 = limited
                Usages: 0,
                ProductCodes: productCodes.ToArray()
            ));
        }

        return coupons;
    }
}
```

## Implementation Checklist

### Test Infrastructure
- [ ] Update test project dependencies (Moq, FluentAssertions, AspNetCore.Mvc.Testing)
- [ ] Configure test-specific appsettings
- [ ] Set up integration test factory
- [ ] Add performance test utilities

### Repository Tests
- [ ] Test CRUD operations with thread safety
- [ ] Validate case-insensitive operations
- [ ] Test concurrent usage operations
- [ ] Verify atomic increment/decrement behavior

### Service Tests
- [ ] Test business logic validation
- [ ] Verify error handling and status codes
- [ ] Test edge cases and boundary conditions
- [ ] Mock repository dependencies correctly

### Controller Integration Tests
- [ ] Test HTTP contracts and status codes
- [ ] Verify authentication middleware
- [ ] Test case-insensitive endpoints
- [ ] Validate JSON serialization/deserialization

### Performance Tests
- [ ] Validate optimized algorithm performance
- [ ] Test scaling characteristics
- [ ] Verify correctness with large datasets
- [ ] Compare with original algorithm benchmarks

## Test Execution Strategy

### Continuous Integration:
```bash
# Run all tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Performance-specific tests
dotnet test --filter "Category=Performance"

# Integration tests only
dotnet test --filter "FullyQualifiedName~Integration"
```

### Coverage Goals:
- **Repository Layer**: 95%+ coverage
- **Service Layer**: 90%+ coverage
- **Controller Layer**: 85%+ coverage
- **Overall Project**: 80%+ coverage

## Time Estimate
**Total**: 3-4 hours
- Repository tests: 1 hour
- Service tests: 1 hour
- Integration tests: 1.5 hours
- Performance validation: 30 minutes
