namespace RedisCashePOC.Domain.Events
{
    public sealed record ProductDeletedEvent(int ProductId, DateTime OccurredAt);
}
