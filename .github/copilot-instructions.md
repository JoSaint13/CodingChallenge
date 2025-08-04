# Copilot Instructions for CodingChallenge

## Project Overview
This is an ASP.NET Core 9.0 Web API for a coupon management system. The API handles coupon creation, retrieval, and usage tracking with support for limited-use coupons in a distributed environment.

## Architecture & Key Components

### Core Models
- `Coupon` record: Immutable data structure with Id, Name, Description, CouponCode, Price, MaxUsages, Usages, and ProductCodes
- Product codes and coupon codes are **case-insensitive** throughout the system
- MaxUsages=0 means unlimited usage; Usages can only increment/decrement by 1

### API Endpoints (DO NOT MODIFY CONTRACTS)
- `GET /coupons?couponCode={code}` - Retrieve coupon by code
- `GET /coupons/{id}` - Retrieve coupon by ID
- `PUT /coupons/{id}` - Create or update coupon
- `GET /coupons/Test/Populate` - Test helper to load data from `data.json`

### Data & Testing
- `data.json`: Contains 10,000+ test coupons for performance testing
- Performance challenges in `Additional Challenges/` folder require optimization
- Unit tests go in `CodingChallenge.WebApi.Tests.Unit` project

## Key Development Patterns

### TODO Challenge Pattern
When solving TODO challenges, follow this format:
```csharp
// TODO-001: Challenge: [Original challenge description]
// Answer: [Your explanation of the problem and solution]
[Your implementation]
```

### API Security
- Uses API key authentication via `X-API-KEY` header
- Swagger configured with ApiKey security scheme
- Assumes internal network access (VPN-protected)

## Critical Requirements

### Distributed System Considerations
- Service will scale with multiple nodes
- Coupon usage tracking must handle concurrency correctly
- Limited-use coupons need proper synchronization

### Case Sensitivity Rules
- All coupon code comparisons: `StringComparer.OrdinalIgnoreCase`
- All product code comparisons: `StringComparer.OrdinalIgnoreCase`

### Performance Optimization
- `PerformanceChallenge.cs` contains O(n²) algorithm that needs optimization
- Focus on reducing nested loops and improving algorithmic complexity
- Use HashSet/Dictionary for O(1) lookups instead of linear searches

## Development Workflow

### Running the Application
```bash
cd src/CodingChallenge.WebApi
dotnet run
```

### Running Tests
```bash
cd CodingChallenge.WebApi.Tests.Unit
dotnet test
```

### Data Population
Hit `GET /coupons/Test/Populate` after startup to load test data from `data.json`

## Integration Context
This service integrates with:
- API Gateway (exposes coupons to frontend)
- Email Service (creates coupons for campaigns)
- Order Service (updates usage counts)
- Pricing Service (validates and applies coupons)

The service only handles coupon CRUD and usage tracking - pricing logic is external.
