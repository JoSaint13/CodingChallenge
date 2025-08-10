# Task 004: API Security & Middleware Implementation (Phase 2 Detailed)

## Overview
This task implements API key authentication middleware to secure the coupon service endpoints while maintaining the existing API contracts. The security layer validates `X-API-KEY` headers as specified in the Swagger configuration.

## Prerequisites
- Complete Task 002 (Core Infrastructure)
- Understand existing Swagger security configuration in `Program.cs`
- Review technical requirements for VPN-protected internal access

## Current Security Configuration Analysis

### Existing Swagger Setup (Program.cs):
```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Coupon", Version = "v1" });
    c.AddSecurityDefinition("ApiKey",
        new OpenApiSecurityScheme
        {
            Description = "ApiKey must appear in header",
            Type = SecuritySchemeType.ApiKey,
            Name = "X-API-KEY",
            In = ParameterLocation.Header,
            Scheme = "ApiKeyScheme"
        });
    var key = new OpenApiSecurityScheme
    {
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" },
        In = ParameterLocation.Header
    };
    var requirement = new OpenApiSecurityRequirement { { key, new List<string>() } };
    c.AddSecurityRequirement(requirement);
});
```

**Current Issue**: Swagger is configured for API key security, but no actual authentication middleware exists.

## Security Implementation Strategy

### Requirements Analysis:
1. **Internal Network Access**: Service assumes VPN-protected environment
2. **Simple Authentication**: API key validation sufficient for internal use
3. **Development Flexibility**: Bypass authentication in development environment
4. **No User Management**: Single or multiple predefined API keys
5. **Minimal Overhead**: Fast validation for high-traffic scenarios

## Detailed Implementation Steps

### Step 4.1: Create API Key Authentication Middleware
**File**: `src/CodingChallenge.WebApi/Middleware/ApiKeyAuthenticationMiddleware.cs`

```csharp
using System.Net;

namespace CodingChallenge.WebApi.Middleware;

public class ApiKeyAuthenticationMiddleware
{
    private const string ApiKeyHeaderName = "X-API-KEY";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyAuthenticationMiddleware> _logger;

    public ApiKeyAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<ApiKeyAuthenticationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for certain paths
        if (ShouldSkipAuthentication(context))
        {
            await _next(context);
            return;
        }

        // Extract API key from header
        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
        {
            _logger.LogWarning("Missing API key in request to {Path}", context.Request.Path);
            await WriteUnauthorizedResponse(context, "API key is required");
            return;
        }

        // Validate API key
        var validApiKeys = GetValidApiKeys();
        if (!validApiKeys.Contains(extractedApiKey.ToString()))
        {
            _logger.LogWarning("Invalid API key provided for request to {Path}", context.Request.Path);
            await WriteUnauthorizedResponse(context, "Invalid API key");
            return;
        }

        // API key is valid, continue to next middleware
        _logger.LogDebug("Valid API key provided for request to {Path}", context.Request.Path);
        await _next(context);
    }

    private bool ShouldSkipAuthentication(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant();

        // Skip authentication for:
        // 1. Development environment
        // 2. Health check endpoints
        // 3. Swagger/OpenAPI endpoints
        // 4. Home controller (app information)

        var isDevelopment = _configuration.GetValue<bool>("Authentication:BypassInDevelopment", true);
        if (isDevelopment && IsInDevelopmentEnvironment())
        {
            return true;
        }

        var skipPaths = new[]
        {
            "/",
            "/swagger",
            "/health",
            "/_health"
        };

        return skipPaths.Any(skipPath => path?.StartsWith(skipPath) == true);
    }

    private bool IsInDevelopmentEnvironment()
    {
        var environment = _configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT");
        return string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase);
    }

    private IEnumerable<string> GetValidApiKeys()
    {
        // Get API keys from configuration
        var apiKeys = _configuration.GetSection("Authentication:ApiKeys").Get<string[]>();

        if (apiKeys == null || apiKeys.Length == 0)
        {
            // Fallback to single API key for backward compatibility
            var singleKey = _configuration.GetValue<string>("Authentication:ApiKey");
            return singleKey != null ? new[] { singleKey } : Array.Empty<string>();
        }

        return apiKeys;
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        context.Response.ContentType = "application/json";

        var response = new { error = message, statusCode = 401 };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
}
```

### Step 4.2: Update Configuration Files
**File**: `src/CodingChallenge.WebApi/appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Authentication": {
    "ApiKeys": [
      "coupon-service-key-prod",
      "api-gateway-key-prod",
      "email-service-key-prod",
      "order-service-key-prod",
      "pricing-service-key-prod"
    ],
    "BypassInDevelopment": true
  }
}
```

**File**: `src/CodingChallenge.WebApi/appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Information",
      "CodingChallenge.WebApi.Middleware": "Debug"
    }
  },
  "Authentication": {
    "ApiKeys": [
      "dev-api-key",
      "test-key-123"
    ],
    "BypassInDevelopment": true
  }
}
```

### Step 4.3: Register Middleware in Pipeline
**File**: `src/CodingChallenge.WebApi/Program.cs`

**Find this section:**
```csharp
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
```

**Replace with:**
```csharp
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add API Key Authentication Middleware
app.UseMiddleware<CodingChallenge.WebApi.Middleware.ApiKeyAuthenticationMiddleware>();

app.UseAuthorization();

app.MapControllers();
```

### Step 4.4: Add Health Check Endpoint (Optional)
**File**: `src/CodingChallenge.WebApi/Controllers/HealthController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<object> Get()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "CouponService"
        });
    }
}
```

### Step 4.5: Enhance Error Handling in Controllers
**File**: `src/CodingChallenge.WebApi/Controllers/CouponsController.cs`

**Add authentication-aware error responses:**
```csharp
// Add to existing controller methods
private ActionResult HandleServiceError(ServiceResult result)
{
    return result.StatusCode switch
    {
        401 => Unauthorized(new { error = result.ErrorMessage }),
        403 => Forbid(result.ErrorMessage),
        404 => NotFound(new { error = result.ErrorMessage }),
        409 => Conflict(new { error = result.ErrorMessage }),
        _ => BadRequest(new { error = result.ErrorMessage })
    };
}
```

## Security Configuration Options

### Multiple API Key Support:
```json
{
  "Authentication": {
    "ApiKeys": [
      "service-specific-key-001",
      "service-specific-key-002",
      "admin-key-001"
    ]
  }
}
```

### Environment-Specific Keys:
```json
{
  "Authentication": {
    "ApiKeys": ["${API_KEY_FROM_ENV_VAR}"],
    "BypassInDevelopment": false
  }
}
```

### Single Key Fallback:
```json
{
  "Authentication": {
    "ApiKey": "single-service-key",
    "BypassInDevelopment": true
  }
}
```

## Testing Strategy

### Unit Tests for Middleware
**File**: `CodingChallenge.WebApi.Tests.Unit/Middleware/ApiKeyAuthenticationMiddlewareTests.cs`

```csharp
public class ApiKeyAuthenticationMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_ValidApiKey_CallsNextMiddleware()
    {
        // Arrange
        var context = CreateHttpContext();
        context.Request.Headers["X-API-KEY"] = "valid-key";

        var configuration = CreateConfigurationWithApiKey("valid-key");
        var nextCalled = false;

        var middleware = new ApiKeyAuthenticationMiddleware(
            _ => { nextCalled = true; return Task.CompletedTask; },
            configuration,
            Mock.Of<ILogger<ApiKeyAuthenticationMiddleware>>());

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(nextCalled);
        Assert.Equal(200, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_MissingApiKey_Returns401()
    {
        // Arrange
        var context = CreateHttpContext();
        var configuration = CreateConfigurationWithApiKey("valid-key");

        var middleware = new ApiKeyAuthenticationMiddleware(
            _ => Task.CompletedTask,
            configuration,
            Mock.Of<ILogger<ApiKeyAuthenticationMiddleware>>());

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.Equal(401, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_DevelopmentEnvironment_SkipsAuthentication()
    {
        // Test bypass in development
    }

    [Fact]
    public async Task InvokeAsync_SwaggerPath_SkipsAuthentication()
    {
        // Test swagger endpoint bypass
    }
}
```

### Integration Tests
**File**: `CodingChallenge.WebApi.Tests.Unit/Integration/AuthenticationIntegrationTests.cs`

```csharp
public class AuthenticationIntegrationTests
{
    [Fact]
    public async Task GetCoupons_WithValidApiKey_ReturnsSuccess()
    {
        // Test end-to-end API call with authentication
    }

    [Fact]
    public async Task GetCoupons_WithoutApiKey_Returns401()
    {
        // Test unauthorized access
    }
}
```

## Implementation Checklist

### Middleware Implementation
- [ ] Create `ApiKeyAuthenticationMiddleware` class
- [ ] Implement header validation logic
- [ ] Add path-based authentication bypass
- [ ] Handle development environment bypass
- [ ] Add comprehensive logging

### Configuration Setup
- [ ] Update `appsettings.json` with API key configuration
- [ ] Configure development-specific keys
- [ ] Add environment variable support
- [ ] Document API key management approach

### Pipeline Integration
- [ ] Register middleware in correct order
- [ ] Ensure middleware runs before authorization
- [ ] Test middleware doesn't interfere with existing functionality
- [ ] Validate Swagger integration still works

### Error Handling
- [ ] Return consistent 401 responses for missing keys
- [ ] Return consistent 401 responses for invalid keys
- [ ] Add proper error logging for security events
- [ ] Maintain existing API contract for authenticated requests

### Testing & Validation
- [ ] Unit tests for middleware logic
- [ ] Integration tests for authentication flow
- [ ] Test development environment bypass
- [ ] Validate Swagger UI functionality with authentication
- [ ] Test all API endpoints with valid/invalid keys

## Security Considerations

### Production Deployment:
1. **API Key Rotation**: Plan for regular key rotation
2. **Environment Variables**: Store keys in secure environment variables
3. **Logging**: Log authentication failures for monitoring
4. **Rate Limiting**: Consider adding rate limiting per API key
5. **HTTPS Only**: Ensure HTTPS in production to protect keys in transit

### Development Workflow:
1. **Local Development**: Use bypass flag for easier development
2. **Testing**: Use well-known test keys for integration tests
3. **Documentation**: Update API documentation with authentication requirements

## Time Estimate
**Total**: 2-3 hours
- Middleware implementation: 1.5 hours
- Configuration setup: 30 minutes
- Testing and validation: 1 hour
