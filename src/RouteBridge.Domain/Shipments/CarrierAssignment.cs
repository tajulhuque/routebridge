using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public enum AssignmentStatus { Tendered, Accepted, Rejected, Cancelled }

public sealed class CarrierAssignment
{
    private CarrierAssignment()
    {
    }

    internal CarrierAssignment(Guid carrierId, DateTime tenderedAtUtc)
        : this(Guid.NewGuid(), carrierId, tenderedAtUtc)
    {
    }

    internal CarrierAssignment(Guid id, Guid carrierId, DateTime tenderedAtUtc)
    {
        if (tenderedAtUtc.Kind != DateTimeKind.Utc)
            throw new DomainRuleException("TimestampMustBeUtc", "Tender timestamp must be UTC.");
        Id = id;
        CarrierId = carrierId;
        TenderedAtUtc = tenderedAtUtc;
        Status = AssignmentStatus.Tendered;
    }

    public Guid Id { get; }
    public Guid CarrierId { get; }
    public DateTime TenderedAtUtc { get; }
    public AssignmentStatus Status { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    internal void Accept(DateTime occurredUtc) => Close(AssignmentStatus.Accepted, occurredUtc);
    internal void Reject(DateTime occurredUtc) => Close(AssignmentStatus.Rejected, occurredUtc);

    internal void Cancel(DateTime occurredUtc)
    {
        if (Status is not (AssignmentStatus.Tendered or AssignmentStatus.Accepted))
            throw new DomainRuleException("AssignmentAlreadyClosed", "Only an open assignment may be cancelled.");
        SetClosed(AssignmentStatus.Cancelled, occurredUtc);
    }

    private void Close(AssignmentStatus status, DateTime occurredUtc)
    {
        if (Status != AssignmentStatus.Tendered)
            throw new DomainRuleException("TenderNotOpen", "Only a tendered assignment may be accepted or rejected.");
        SetClosed(status, occurredUtc);
    }

    private void SetClosed(AssignmentStatus status, DateTime occurredUtc)
    {
        if (occurredUtc.Kind != DateTimeKind.Utc)
            throw new DomainRuleException("TimestampMustBeUtc", "Assignment timestamp must be UTC.");
        Status = status;
        ClosedAtUtc = occurredUtc;
    }
}
