namespace Forest.Minimal.Payment.Models;

public sealed class PaymentEvent : IEntity<EntityId>
{
    public EntityId Key { get; init; } = Guid.CreateVersion7();
    public required string EventId { get; init; }
    public required string Type { get; init; }
    public DateTimeOffset Register { get; init; } = DateTimeOffset.UtcNow;
}
