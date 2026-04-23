using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Infrastructure.Cache;
using RedisCashePOC.Infrastructure.Repositories;
using StackExchange.Redis;


namespace RedisCashePOC.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("ProductsDb"));


            services.AddScoped<IProductRepository, ProductRepository>();
            var redisConnection = configuration.GetConnectionString("Redis")!;

            services.AddSingleton<IConnectionMultiplexer>(_ =>
                 ConnectionMultiplexer.Connect(new ConfigurationOptions
                 {
                     EndPoints = { redisConnection },
                     AbortOnConnectFail = false,   // Don't crash app on Redis downtime
                     ConnectRetry = 3,
                     ConnectTimeout = 5000,
                     ReconnectRetryPolicy = new ExponentialRetry(5000)
                 }));

            services.AddStackExchangeRedisCache(options => options.Configuration = redisConnection);

            // ── Port Implementations ──────────────────────────────────────────
            services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddSingleton<IEventPublisher, RedisEventPublisher>();
            services.AddSingleton<IEventSubscriber, RedisEventSubscriber>();

            return services;
        }
    }
}
