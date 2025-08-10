# Hexagonal Architecture Implementation

## Overview
This solution implements the **Hexagonal Architecture** (also known as Ports and Adapters or Clean Architecture) pattern to create a maintainable, testable, and technology-agnostic coupon management system.

## Architecture Layers

### 🎯 Domain Layer (`CodingChallenge.Domain`)
**Core business logic and entities - dependency-free**

```
CodingChallenge.Domain/
├── Entities/
│   └── Coupon.cs                    # Core domain entity (immutable record)
├── Repositories/
│   └── ICouponRepository.cs         # Domain repository interface (port)
└── Services/
    └── IDomainService.cs            # Domain service interfaces
```

**Key Principles:**
- ✅ No external dependencies
- ✅ Immutable domain entities using records
- ✅ Business rules encapsulated in entities
- ✅ Repository interfaces define contracts

### 🎯 Application Layer (`CodingChallenge.Application`)
**Use cases and business orchestration**

```
CodingChallenge.Application/
├── Services/
│   ├── ICouponService.cs            # Application service interface
│   ├── IPerformanceChallengeService.cs
│   └── Implementations/
│       └── CouponService.cs         # Business logic implementation
├── Common/
│   └── ServiceResult.cs             # Functional result pattern
└── DependencyInjection.cs           # Service registration
```

**Key Principles:**
- ✅ Depends only on Domain layer
- ✅ Contains business use cases
- ✅ Functional result pattern with `ServiceResult<T>`
- ✅ Clean separation of concerns

### 🎯 Infrastructure Layer (`CodingChallenge.Infrastructure`)
**External concerns implementation**

```
CodingChallenge.Infrastructure/
├── Persistence/
│   ├── CouponDbContext.cs           # Entity Framework DbContext
│   └── Entities/
│       └── CouponEntity.cs          # EF entity with optimistic concurrency
├── Repositories/
│   └── CouponRepository.cs          # EF-based repository implementation
└── DependencyInjection.cs           # Infrastructure registration
```

**Key Principles:**
- ✅ Implements Domain repository interfaces
- ✅ Entity Framework with InMemory database
- ✅ Optimistic concurrency with RowVersion
- ✅ Case-insensitive queries
- ✅ 3-retry strategy for concurrency conflicts

### 🎯 API Layer (`CodingChallenge.Api`)
**HTTP adapters and presentation**

```
CodingChallenge.Api/
├── Controllers/
│   ├── CouponsController.cs         # REST API endpoints
│   └── HomeController.cs            # Application info
├── Program.cs                       # Application entry point
└── appsettings.json                 # Configuration
```

**Key Principles:**
- ✅ Depends on Application and Infrastructure layers
- ✅ HTTP-specific concerns only
- ✅ Swagger/OpenAPI documentation
- ✅ Functional result pattern mapping

## Modern C# Features Used

### 🔥 Primary Constructors
```csharp
public class CouponService(ICouponRepository repository) : ICouponService
public class CouponRepository(CouponDbContext context) : ICouponRepository
```

### 🔥 Records and Pattern Matching
```csharp
public record Coupon(Guid Id, string Name, ...);
public record ServiceResult<T>(bool Success, T? Data, string? ErrorMessage, int StatusCode);

return result.Match<ActionResult<Coupon>>(
    onSuccess: data => Ok(data),
    onError: (error, statusCode) => StatusCode(statusCode, new { error }));
```

### 🔥 Collection Expressions
```csharp
var coupons = [.. productCodes];
var testData = ["PRODUCT1", "PRODUCT2"];
```

## Testing Strategy

### 📋 Test Projects Structure
```
tests/
├── CodingChallenge.Domain.Tests/          # Domain logic tests
├── CodingChallenge.Application.Tests/     # Use case tests
├── CodingChallenge.Infrastructure.Tests/  # EF repository tests
├── CodingChallenge.Api.Tests/             # API integration tests
└── CodingChallenge.WebApi.Tests.Unit/     # Legacy compatibility tests
```

### 📋 Testing Frameworks
- **xUnit**: Modern test framework with Theory/MemberData patterns
- **NSubstitute**: Clean mocking syntax for interfaces
- **Shouldly**: Expressive assertions for better readability
- **Entity Framework InMemory**: Isolated database tests

### 📋 Test Patterns
```csharp
[Theory]
[MemberData(nameof(BasicScenarioTestData))]
public void TestMethod(IEnumerable<Coupon> coupons, int expectedCount, string scenario)
{
    // Arrange, Act, Assert with Shouldly
    result.ShouldBe(expectedCount);
}
```

## Dependency Flow

```
┌─────────────────┐
│   CodingChallenge.Api    │  ← HTTP Adapters
│   (Controllers)     │
└─────────┬───────────┘
          │ depends on
          ▼
┌─────────────────┐
│ CodingChallenge.Application │  ← Use Cases
│   (Services)         │
└─────────┬───────────┘
          │ depends on
          ▼
┌─────────────────┐
│  CodingChallenge.Domain    │  ← Core Business
│   (Entities)         │
└───────────────────┘
          ▲
          │ implements
┌─────────┴───────────┐
│ CodingChallenge.Infrastructure │  ← External Concerns
│   (EF, Databases)    │
└─────────────────────┘
```

## Key Benefits

### ✅ **Testability**
- Easy unit testing with mocked dependencies
- Infrastructure can be swapped without affecting business logic
- Isolated layer testing

### ✅ **Maintainability**
- Clear separation of concerns
- Changes in one layer don't ripple through others
- Easy to understand and modify

### ✅ **Technology Independence**
- Domain logic independent of frameworks
- Database can be changed without affecting business rules
- Easy migration between different persistence technologies

### ✅ **Modern C# Patterns**
- Primary constructors for clean dependency injection
- Functional result patterns instead of exceptions
- Immutable domain entities with records
- Advanced pattern matching throughout

## Getting Started

### 🚀 Build and Run
```bash
# Build the hexagonal architecture solution
dotnet build

# Run the new API (hexagonal architecture)
cd src/CodingChallenge.Api
dotnet run

# Run legacy API (backward compatibility)
cd src/CodingChallenge.WebApi
dotnet run

# Run all tests
dotnet test
```

### 🚀 API Usage
```bash
# Access new hexagonal API
curl https://localhost:7071/api/coupons

# Access legacy API (compatibility)
curl https://localhost:7072/coupons
```

### 🚀 Development Workflow
1. **Domain First**: Start with entities and domain rules
2. **Application Layer**: Implement use cases
3. **Infrastructure**: Add persistence implementations
4. **API**: Create HTTP adapters

## Migration Notes

The solution maintains **backward compatibility** with the original `CodingChallenge.WebApi` project while introducing the new hexagonal architecture in separate projects. This allows for:

- **Gradual Migration**: Teams can migrate functionality incrementally
- **A/B Testing**: Compare performance between architectures
- **Risk Mitigation**: Fallback to legacy implementation if needed

## Performance Optimizations

- **Optimistic Concurrency**: EF RowVersion for conflict resolution
- **Retry Patterns**: 3-retry strategy with exponential backoff
- **Async Throughout**: Full async/await implementation
- **InMemory Database**: Fast testing and development
- **Case-Insensitive Queries**: Optimized string comparisons

This architecture provides a solid foundation for scalable, maintainable, and testable coupon management functionality.
