namespace RedisCashePOC.Application.Interfaces
{
    public interface IEventSubscriber
    {
        Task SubscribeAsync<TEvent>(string channel, Func<TEvent, Task> handler) where TEvent : class;
    }
}
