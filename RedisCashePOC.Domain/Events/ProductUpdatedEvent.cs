namespace RedisCashePOC.Domain.Events
{

    public sealed record ProductUpdatedEvent(int ProductId, DateTime OccurredAt);
}
