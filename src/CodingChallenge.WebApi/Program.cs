using CodingChallenge.WebApi.Additional_Challenges;
using CodingChallenge.WebApi.Domain.Interfaces;
using CodingChallenge.WebApi.Infrastructure.Persistence;
using CodingChallenge.WebApi.Infrastructure.Services;
using CodingChallenge.WebApi.Middleware;
using CodingChallenge.WebApi.Services;
using Microsoft.OpenApi.Models;

namespace CodingChallenge.WebApi;

public sealed class Program
{
    public static Task Main(string[] args)
    {
        var builder = WebApplication
            .CreateBuilder(args);

        // Add services to the container.

        builder
            .Services
            .AddControllers();

        // Register infrastructure services
        builder.Services.AddSingleton<InMemoryDataStore>();
        builder.Services.AddScoped<IUnitOfWork, InMemoryUnitOfWork>();
        builder.Services.AddSingleton<IDistributedLockService, InMemoryDistributedLockService>();

        // Register business services
        builder.Services.AddScoped<ICouponService, CouponService>();

        // Register additional challenge services
        builder.Services.AddScoped<IPerformanceChallengeRepository, PerformanceChallengeRepository>();
        builder.Services.AddScoped<PerformanceChallenge>();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder
            .Services
            .AddEndpointsApiExplorer();
        builder
            .Services.AddSwaggerGen(c =>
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

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

        app.UseAuthorization();

        app.MapControllers();

        return app.RunAsync();
    }
}