using Microsoft.Extensions.Logging;
using RedisCashePOC.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisCashePOC.Infrastructure.Cache
{
    public sealed class RedisEventPublisher : IEventPublisher
    {
        private readonly ISubscriber _subscriber;
        private readonly ILogger<RedisEventPublisher> _logger;
        public RedisEventPublisher(IConnectionMultiplexer redis, ILogger<RedisEventPublisher> logger)
        {
            _subscriber = redis.GetSubscriber();
            _logger = logger;
        }
        public async Task PublishAsync<TEvent>(TEvent @event) where TEvent : class
        {
            var channel = typeof(TEvent).Name;
            var payload = JsonSerializer.Serialize(@event);

            var receivers = await _subscriber.PublishAsync(RedisChannel.Literal(channel), payload);

            _logger.LogInformation("[Pub/Sub PUBLISH] channel={Channel}, receivers={Count}, payload={Payload}",
                channel, receivers, payload);
        }
    }
}
