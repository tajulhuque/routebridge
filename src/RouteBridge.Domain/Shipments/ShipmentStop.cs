using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public enum StopType { Pickup, Delivery }
public enum StopStatus { Pending, Arrived, Completed, Cancelled }

public sealed class ShipmentStop
{
    private ShipmentStop()
    {
    }

    internal ShipmentStop(int sequence, StopType type, DateTime scheduledUtc)
        : this(Guid.NewGuid(), sequence, type, scheduledUtc)
    {
    }

    internal ShipmentStop(Guid id, int sequence, StopType type, DateTime scheduledUtc)
    {
        if (sequence < 1)
            throw new DomainRuleException("InvalidStopSequence", "Stop sequence must be one or greater.");
        EnsureUtc(scheduledUtc, nameof(scheduledUtc));
        Id = id;
        Sequence = sequence;
        Type = type;
        ScheduledUtc = scheduledUtc;
    }

    public Guid Id { get; }
    public int Sequence { get; internal set; }
    public StopType Type { get; }
    public DateTime ScheduledUtc { get; }
    public StopStatus Status { get; private set; }
    public DateTime? ActualArrivalUtc { get; private set; }
    public DateTime? ActualDepartureUtc { get; private set; }

    public void Arrive(DateTime occurredUtc)
    {
        EnsureUtc(occurredUtc, nameof(occurredUtc));
        if (Status != StopStatus.Pending)
            throw new DomainRuleException("StopNotPending", "Only a pending stop may be marked arrived.");
        ActualArrivalUtc = occurredUtc;
        Status = StopStatus.Arrived;
    }

    internal void Complete(DateTime occurredUtc)
    {
        EnsureUtc(occurredUtc, nameof(occurredUtc));
        if (Status != StopStatus.Arrived)
            throw new DomainRuleException("StopNotArrived", "A stop must be arrived before it can be completed.");
        if (occurredUtc < ActualArrivalUtc!.Value)
            throw new DomainRuleException("DepartureBeforeArrival", "Stop departure cannot precede arrival.");
        ActualDepartureUtc = occurredUtc;
        Status = StopStatus.Completed;
    }

    internal void Cancel()
    {
        if (Status is StopStatus.Completed or StopStatus.Cancelled)
            throw new DomainRuleException("StopCannotBeCancelled", "A completed or cancelled stop cannot be cancelled.");
        Status = StopStatus.Cancelled;
    }

    private static void EnsureUtc(DateTime value, string name)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new DomainRuleException("TimestampMustBeUtc", $"{name} must be UTC.");
    }
}
