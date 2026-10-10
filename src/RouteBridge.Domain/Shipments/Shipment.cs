using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public sealed class Shipment
{
    private readonly List<ShipmentActivity> _activities = [];
    public IReadOnlyList<ShipmentActivity> Activities => _activities;
    public Guid ExecutionVersion { get; private set; }
    private readonly List<ShipmentStop> _stops = [];
    private readonly List<CarrierAssignment> _assignments = [];
    private readonly List<ShipmentCharge> _charges = [];
    private readonly List<ShipmentDocument> _documents = [];
    private DateTime? _invoicedAtUtc;
    private decimal? _invoiceCustomerAmount;

    private Shipment()
    {
        ReferenceNumber = null!;
    }

    public Shipment(Guid id, string referenceNumber, EquipmentType equipmentType,
        decimal customerCharge, decimal carrierPay, Guid? customerId = null)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new DomainRuleException("ReferenceNumberRequired", "A shipment reference number is required.");
        if (customerCharge < 0 || carrierPay < 0)
            throw new DomainRuleException("BaseAmountNegative", "Base shipment amounts cannot be negative.");
        Id = id;
        CustomerId = customerId;
        ReferenceNumber = referenceNumber.Trim();
        EquipmentType = equipmentType;
        CustomerCharge = customerCharge;
        CarrierPay = carrierPay;
    }

    public Guid Id { get; }
    public Guid? CustomerId { get; }
    public string ReferenceNumber { get; }
    public EquipmentType EquipmentType { get; }
    public decimal CustomerCharge { get; }
    public decimal CarrierPay { get; }
    public ShipmentStatus Status { get; private set; }
    public Invoice? Invoice => _invoicedAtUtc.HasValue && _invoiceCustomerAmount.HasValue
        ? new Invoice(_invoicedAtUtc.Value, _invoiceCustomerAmount.Value)
        : null;
    public IReadOnlyList<ShipmentStop> Stops => _stops;
    public IReadOnlyList<CarrierAssignment> Assignments => _assignments;
    public IReadOnlyList<ShipmentCharge> Charges => _charges;
    public IReadOnlyList<ShipmentDocument> Documents => _documents;
    public decimal InvoiceableAmount => CustomerCharge + _charges.Sum(x => x.CustomerAmount);

    public ShipmentStop AddStop(StopType type, DateTime scheduledUtc)
    {
        EnsureDraft();
        if (_stops.Count > 0 && scheduledUtc < _stops[^1].ScheduledUtc)
            throw new DomainRuleException("StopScheduleOutOfOrder", "Stop schedules cannot move backward by sequence.");
        var stop = new ShipmentStop(_stops.Count + 1, type, scheduledUtc);
        _stops.Add(stop);
        return stop;
    }

    public void RemoveStop(int sequence)
    {
        EnsureDraft();
        var stop = FindStop(sequence);
        _stops.Remove(stop);
        for (var index = 0; index < _stops.Count; index++) _stops[index].Sequence = index + 1;
    }

    public void MarkReadyForAssignment()
    {
        RequireStatus(ShipmentStatus.Draft);
        if (!_stops.Any(x => x.Type == StopType.Pickup) || !_stops.Any(x => x.Type == StopType.Delivery))
            throw new DomainRuleException("PickupAndDeliveryRequired", "At least one pickup and delivery are required.");
        var firstPickup = _stops.First(x => x.Type == StopType.Pickup);
        var firstDelivery = _stops.First(x => x.Type == StopType.Delivery);
        if (firstDelivery.ScheduledUtc <= firstPickup.ScheduledUtc)
            throw new DomainRuleException("DeliveryAfterPickupRequired", "Scheduled delivery must be after pickup.");
        Status = ShipmentStatus.ReadyForAssignment;
    }

    public CarrierAssignment Tender(Carrier carrier, DateOnly businessDate, DateTime occurredUtc)
    {
        RequireStatus(ShipmentStatus.ReadyForAssignment);
        if (_assignments.Any(x => x.Status is AssignmentStatus.Tendered or AssignmentStatus.Accepted))
            throw new DomainRuleException("CurrentAssignmentExists", "The shipment already has a current assignment.");
        var eligibility = carrier.EvaluateEligibility(EquipmentType, businessDate);
        if (!eligibility.IsEligible)
            throw new DomainRuleException("CarrierIneligible", string.Join(", ", eligibility.Reasons));
        var assignment = new CarrierAssignment(carrier.Id, occurredUtc);
        _assignments.Add(assignment);
        return assignment;
    }

    public void AcceptTender(CarrierAssignment assignment, DateTime occurredUtc)
    {
        EnsureOwned(assignment);
        RequireStatus(ShipmentStatus.ReadyForAssignment);
        assignment.Accept(occurredUtc);
        Status = ShipmentStatus.Assigned;
    }

    public void RejectTender(CarrierAssignment assignment, DateTime occurredUtc)
    {
        EnsureOwned(assignment);
        RequireStatus(ShipmentStatus.ReadyForAssignment);
        assignment.Reject(occurredUtc);
    }

    public void CancelAssignment(CarrierAssignment assignment, DateTime occurredUtc)
    {
        EnsureOwned(assignment);
        if (Status is not (ShipmentStatus.ReadyForAssignment or ShipmentStatus.Assigned))
            throw InvalidStatus();
        assignment.Cancel(occurredUtc);
        Status = ShipmentStatus.ReadyForAssignment;
    }

    public void ArriveStop(int sequence, DateTime occurredUtc)
    {
        RequireExecutionStatus();
        FindStop(sequence).Arrive(occurredUtc);
        RecordActivity("Arrived", sequence, occurredUtc);
    }

    public void CompleteStop(int sequence, DateTime occurredUtc)
    {
        RequireExecutionStatus();
        var stop = FindStop(sequence);
        if (_stops.Any(x => x.Sequence < sequence && x.Status != StopStatus.Completed))
            throw new DomainRuleException("PriorStopIncomplete", "Required stops must be completed in sequence.");
        stop.Complete(occurredUtc);
        RecordActivity("Completed", sequence, occurredUtc);
    }

    public void StartTransit()
    {
        RequireStatus(ShipmentStatus.Assigned);
        if (!_stops.Any(x => x.Type == StopType.Pickup && x.Status == StopStatus.Completed))
            throw new DomainRuleException("PickupCompletionRequired", "A pickup must be completed before transit starts.");
        Status = ShipmentStatus.InTransit;
        RecordActivity("InTransit", null, DateTime.UtcNow);
    }

    public void MarkDelivered()
    {
        RequireStatus(ShipmentStatus.InTransit);
        if (_stops.Any(x => x.Status != StopStatus.Completed))
            throw new DomainRuleException("AllStopsCompletionRequired", "All required stops must be completed.");
        Status = ShipmentStatus.Delivered;
        RecordActivity("Delivered", null, DateTime.UtcNow);
    }

    public void AddCharge(ShipmentCharge charge)
    {
        if (Status is ShipmentStatus.Invoiced or ShipmentStatus.Cancelled)
            throw new DomainRuleException("ChargesLocked", "Charges cannot be changed after invoicing or cancellation.");
        _charges.Add(charge);
    }

    public void AddDocument(ShipmentDocument document)
    {
        if (Status is ShipmentStatus.Cancelled or ShipmentStatus.Invoiced)
            throw new DomainRuleException("DocumentsLocked", "Documents cannot be added in the current status.");
        _documents.Add(document);
        if (document.Type == DocumentType.ProofOfDelivery && Status == ShipmentStatus.Delivered)
            Status = ShipmentStatus.ReadyToInvoice;
    }

    public Invoice CreateInvoice(DateTime occurredUtc)
    {
        RequireStatus(ShipmentStatus.ReadyToInvoice);
        if (occurredUtc.Kind != DateTimeKind.Utc)
            throw new DomainRuleException("TimestampMustBeUtc", "Invoice timestamp must be UTC.");
        _invoicedAtUtc = occurredUtc;
        _invoiceCustomerAmount = InvoiceableAmount;
        Status = ShipmentStatus.Invoiced;
        return Invoice!;
    }

    public void Cancel()
    {
        if (Status is ShipmentStatus.Delivered or ShipmentStatus.ReadyToInvoice or ShipmentStatus.Invoiced or ShipmentStatus.Cancelled)
            throw new DomainRuleException("ShipmentCannotBeCancelled", "The shipment cannot be cancelled in its current status.");
        Status = ShipmentStatus.Cancelled;
    }

    private void RecordActivity(string action, int? sequence, DateTime occurredUtc)
    {
        _activities.Add(new ShipmentActivity(action, sequence, occurredUtc, DateTime.UtcNow));
        ExecutionVersion = Guid.NewGuid();
    }

    private ShipmentStop FindStop(int sequence) =>
        _stops.SingleOrDefault(x => x.Sequence == sequence)
        ?? throw new DomainRuleException("StopNotFound", $"Stop {sequence} was not found.");

    private void EnsureDraft()
    {
        if (Status != ShipmentStatus.Draft)
            throw new DomainRuleException("PlanLocked", "The stop plan cannot change after assignment readiness.");
    }

    private void RequireExecutionStatus()
    {
        if (Status is not (ShipmentStatus.Assigned or ShipmentStatus.InTransit))
            throw InvalidStatus();
    }

    private void RequireStatus(ShipmentStatus expected)
    {
        if (Status != expected) throw InvalidStatus();
    }

    private DomainRuleException InvalidStatus() =>
        new("InvalidShipmentStatus", $"The operation is not valid while the shipment is {Status}.");

    private void EnsureOwned(CarrierAssignment assignment)
    {
        if (!_assignments.Contains(assignment))
            throw new DomainRuleException("AssignmentNotFound", "The assignment does not belong to this shipment.");
    }
}
