using Microsoft.Extensions.Logging;
using RedisCashePOC.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisCashePOC.Infrastructure.Cache
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _db;
        private readonly IServer _server;
        private readonly ILogger<RedisCacheService> _logger;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
        {
            _db = redis.GetDatabase();
            _server = redis.GetServer(redis.GetEndPoints().First());
            _logger = logger;
        }
        public async Task<T?> GetAsync<T>(string key)
        {
            var value = await _db.StringGetAsync(key);

            if (value.IsNullOrEmpty)
            {
                _logger.LogDebug("[Cache MISS] key={Key}", key);
                return default;
            }

            _logger.LogDebug("[Cache HIT] key={Key}", key);
            return JsonSerializer.Deserialize<T>(value!, JsonOptions);
        }
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var json = JsonSerializer.Serialize(value, JsonOptions);
            await _db.StringSetAsync(key, json, expiry ?? TimeSpan.FromMinutes(10));
            _logger.LogDebug("[Cache SET] key={Key}, ttl={TTL}", key, expiry);
        }

        public async Task RemoveAsync(string key)
        {
            await _db.KeyDeleteAsync(key);
            _logger.LogDebug("[Cache REMOVE] key={Key}", key);
        }
        public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null, CancellationToken ct = default)
        {
            var cached = await GetAsync<T>(key);
            if (cached is not null) return cached;

            var fresh = await factory();
            await SetAsync(key, fresh, expiry);
            return fresh;
        }
        public async Task InvalidateByPatternAsync(string pattern)
        {
            var keys = _server.Keys(pattern: pattern).ToArray();
            if (keys.Length == 0) return;

            await _db.KeyDeleteAsync(keys);
            _logger.LogInformation("[Cache INVALIDATE] pattern={Pattern}, count={Count}", pattern, keys.Length);
        }
    }
}
