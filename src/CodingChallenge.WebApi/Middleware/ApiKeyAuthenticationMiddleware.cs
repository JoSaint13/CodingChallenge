using Microsoft.Extensions.Primitives;

namespace CodingChallenge.WebApi.Middleware;

public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyAuthenticationMiddleware> _logger;
    private const string ApiKeyHeaderName = "X-API-KEY";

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
        if (context.Request.Path.StartsWithSegments("/swagger") || 
            context.Request.Path.Value == "/" ||
            context.Request.Path.Value == "/index.html")
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out StringValues extractedApiKey))
        {
            _logger.LogWarning("API Key was not provided");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key was not provided");
            return;
        }

        var apiKey = _configuration.GetValue<string>("ApiKey");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogError("API Key is not configured");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("API Key is not configured");
            return;
        }

        if (!apiKey.Equals(extractedApiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning("Invalid API Key provided");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        await _next(context);
    }
}