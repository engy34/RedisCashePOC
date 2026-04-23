using Microsoft.Extensions.Logging;
using RedisCashePOC.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisCashePOC.Infrastructure.Cache
{
    public sealed class RedisEventSubscriber : IEventSubscriber
    {
        private readonly ISubscriber _subscriber;
        private readonly ILogger<RedisEventSubscriber> _logger;

        public RedisEventSubscriber(IConnectionMultiplexer redis, ILogger<RedisEventSubscriber> logger)
        {
            _subscriber = redis.GetSubscriber();
            _logger = logger;
        }
        public async Task SubscribeAsync<TEvent>(string channel, Func<TEvent, Task> handler) where TEvent : class
        {
            await _subscriber.SubscribeAsync(RedisChannel.Literal(channel), async (_, message) =>
                {
                    _logger.LogInformation("[Pub/Sub RECEIVE] channel={Channel}", channel);
                    var @event = JsonSerializer.Deserialize<TEvent>(message!);
                    if (@event is not null)
                        await handler(@event);
                });
        }
    }
}
