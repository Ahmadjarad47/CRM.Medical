using CRM.Medical.Application.Common.Caching;
using CRM.Medical.Infrastructure.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>In-process cache plus a distributed cache: Redis when configured, memory otherwise.</summary>
internal static class CachingRegistration
{
    public static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisCache(opts => opts.Configuration = redisConnection);
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(redisConnection));
        }
        else
        {
            // Fallback to in-memory cache when Redis is not configured (local dev without Docker)
            services.AddDistributedMemoryCache();
        }

        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }
}
