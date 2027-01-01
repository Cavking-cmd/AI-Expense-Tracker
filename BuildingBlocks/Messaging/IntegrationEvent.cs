namespace BuildingBlocks.Messaging;

/// <summary>The base for messages services send each other, such as "an expense was recorded".</summary>
public abstract record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
