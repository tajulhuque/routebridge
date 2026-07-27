using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Common;
using RouteBridge.Domain.Shipments;
using Xunit;

#pragma warning disable CA1707 // Behavior-style test names are intentionally sentence-like.

namespace RouteBridge.Domain.Tests;

public sealed class ShipmentTests
{
    private static readonly DateTime PickupUtc = new(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime DeliveryUtc = PickupUtc.AddHours(8);

    [Fact]
    public void Ready_requires_a_pickup_and_delivery()
    {
        var shipment = CreateShipment();
        shipment.AddStop(StopType.Pickup, PickupUtc);

        var error = Assert.Throws<DomainRuleException>(shipment.MarkReadyForAssignment);

        Assert.Equal("PickupAndDeliveryRequired", error.Code);
        Assert.Equal(ShipmentStatus.Draft, shipment.Status);
    }

    [Fact]
    public void Stops_must_have_nondecreasing_schedules()
    {
        var shipment = CreateShipment();
        shipment.AddStop(StopType.Pickup, PickupUtc);

        var error = Assert.Throws<DomainRuleException>(
            () => shipment.AddStop(StopType.Delivery, PickupUtc.AddMinutes(-1)));

        Assert.Equal("StopScheduleOutOfOrder", error.Code);
    }

    [Fact]
    public void Delivery_must_be_after_pickup()
    {
        var shipment = CreateShipment();
        shipment.AddStop(StopType.Delivery, PickupUtc);
        shipment.AddStop(StopType.Pickup, PickupUtc);

        var error = Assert.Throws<DomainRuleException>(shipment.MarkReadyForAssignment);

        Assert.Equal("DeliveryAfterPickupRequired", error.Code);
    }

    [Fact]
    public void Plan_is_locked_after_becoming_ready()
    {
        var shipment = ReadyShipment();

        var error = Assert.Throws<DomainRuleException>(
            () => shipment.AddStop(StopType.Delivery, DeliveryUtc.AddHours(1)));

        Assert.Equal("PlanLocked", error.Code);
    }

    [Fact]
    public void Eligible_carrier_can_be_tendered_and_accept()
    {
        var shipment = ReadyShipment();
        var assignment = shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc);

        shipment.AcceptTender(assignment, PickupUtc.AddMinutes(1));

        Assert.Equal(AssignmentStatus.Accepted, assignment.Status);
        Assert.Equal(ShipmentStatus.Assigned, shipment.Status);
    }

    [Fact]
    public void Ineligible_carrier_returns_stable_reasons()
    {
        var carrier = new Carrier(Guid.NewGuid(), "Closed Carrier", false, new DateOnly(2026, 7, 31),
            [EquipmentType.Flatbed]);

        var result = carrier.EvaluateEligibility(EquipmentType.DryVan, new DateOnly(2026, 8, 1));

        Assert.False(result.IsEligible);
        Assert.Equal(
            [CarrierEligibilityReason.CarrierInactive, CarrierEligibilityReason.InsuranceExpired,
                CarrierEligibilityReason.EquipmentNotSupported],
            result.Reasons);
    }

    [Fact]
    public void Insurance_is_valid_through_expiration_date()
    {
        var carrier = new Carrier(Guid.NewGuid(), "Carrier", true, new DateOnly(2026, 8, 1),
            [EquipmentType.DryVan]);

        Assert.True(carrier.EvaluateEligibility(EquipmentType.DryVan, new DateOnly(2026, 8, 1)).IsEligible);
    }

    [Fact]
    public void Only_one_current_assignment_is_allowed()
    {
        var shipment = ReadyShipment();
        shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc);

        var error = Assert.Throws<DomainRuleException>(() =>
            shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc));

        Assert.Equal("CurrentAssignmentExists", error.Code);
    }

    [Fact]
    public void Rejected_tender_allows_another_tender()
    {
        var shipment = ReadyShipment();
        var first = shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc);
        shipment.RejectTender(first, PickupUtc.AddMinutes(1));

        var second = shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc.AddMinutes(2));

        Assert.Equal(AssignmentStatus.Tendered, second.Status);
    }

    [Fact]
    public void Stops_must_complete_in_sequence()
    {
        var shipment = AssignedShipment();
        shipment.ArriveStop(2, DeliveryUtc);

        var error = Assert.Throws<DomainRuleException>(
            () => shipment.CompleteStop(2, DeliveryUtc.AddMinutes(1)));

        Assert.Equal("PriorStopIncomplete", error.Code);
    }

    [Fact]
    public void Transit_requires_completed_pickup_and_is_explicit()
    {
        var shipment = AssignedShipment();
        var error = Assert.Throws<DomainRuleException>(shipment.StartTransit);
        Assert.Equal("PickupCompletionRequired", error.Code);

        shipment.ArriveStop(1, PickupUtc);
        shipment.CompleteStop(1, PickupUtc.AddMinutes(30));
        Assert.Equal(ShipmentStatus.Assigned, shipment.Status);

        shipment.StartTransit();
        Assert.Equal(ShipmentStatus.InTransit, shipment.Status);
    }

    [Fact]
    public void Delivery_requires_all_stops_and_is_explicit()
    {
        var shipment = InTransitShipment();
        var error = Assert.Throws<DomainRuleException>(shipment.MarkDelivered);
        Assert.Equal("AllStopsCompletionRequired", error.Code);

        shipment.ArriveStop(2, DeliveryUtc);
        shipment.CompleteStop(2, DeliveryUtc.AddMinutes(30));
        Assert.Equal(ShipmentStatus.InTransit, shipment.Status);

        shipment.MarkDelivered();
        Assert.Equal(ShipmentStatus.Delivered, shipment.Status);
    }

    [Fact]
    public void Proof_of_delivery_promotes_delivered_shipment()
    {
        var shipment = DeliveredShipment();

        shipment.AddDocument(new ShipmentDocument(
            DocumentType.ProofOfDelivery, "pod.pdf", "shipments/pod.pdf", DeliveryUtc.AddHours(1)));

        Assert.Equal(ShipmentStatus.ReadyToInvoice, shipment.Status);
    }

    [Fact]
    public void Non_pod_document_does_not_promote_delivered_shipment()
    {
        var shipment = DeliveredShipment();

        shipment.AddDocument(new ShipmentDocument(
            DocumentType.BillOfLading, "bol.pdf", "shipments/bol.pdf", DeliveryUtc.AddHours(1)));

        Assert.Equal(ShipmentStatus.Delivered, shipment.Status);
    }

    [Fact]
    public void Invoice_uses_customer_amounts_only()
    {
        var shipment = DeliveredShipment();
        shipment.AddCharge(new ShipmentCharge(ChargeType.Lumper, 150m, 125m));
        shipment.AddCharge(new ShipmentCharge(ChargeType.Detention, 250m, 200m));
        shipment.AddDocument(new ShipmentDocument(
            DocumentType.ProofOfDelivery, "pod.pdf", "pod", DeliveryUtc.AddHours(1)));

        var invoice = shipment.CreateInvoice(DeliveryUtc.AddHours(2));

        Assert.Equal(1400m, invoice.CustomerAmount);
        Assert.Equal(ShipmentStatus.Invoiced, shipment.Status);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void Charge_components_cannot_be_negative(decimal customer, decimal carrier)
    {
        var error = Assert.Throws<DomainRuleException>(
            () => new ShipmentCharge(ChargeType.Other, customer, carrier));

        Assert.Equal("ChargeAmountNegative", error.Code);
    }

    [Fact]
    public void Persisted_timestamps_must_be_utc()
    {
        var shipment = AssignedShipment();

        var error = Assert.Throws<DomainRuleException>(
            () => shipment.ArriveStop(1, DateTime.SpecifyKind(PickupUtc, DateTimeKind.Local)));

        Assert.Equal("TimestampMustBeUtc", error.Code);
    }

    private static Shipment CreateShipment() =>
        new(Guid.NewGuid(), "RB-1001", EquipmentType.DryVan, 1000m, 700m);

    private static Shipment ReadyShipment()
    {
        var shipment = CreateShipment();
        shipment.AddStop(StopType.Pickup, PickupUtc);
        shipment.AddStop(StopType.Delivery, DeliveryUtc);
        shipment.MarkReadyForAssignment();
        return shipment;
    }

    private static Shipment AssignedShipment()
    {
        var shipment = ReadyShipment();
        var assignment = shipment.Tender(EligibleCarrier(), new DateOnly(2026, 8, 1), PickupUtc.AddHours(-1));
        shipment.AcceptTender(assignment, PickupUtc.AddMinutes(-30));
        return shipment;
    }

    private static Shipment InTransitShipment()
    {
        var shipment = AssignedShipment();
        shipment.ArriveStop(1, PickupUtc);
        shipment.CompleteStop(1, PickupUtc.AddMinutes(30));
        shipment.StartTransit();
        return shipment;
    }

    private static Shipment DeliveredShipment()
    {
        var shipment = InTransitShipment();
        shipment.ArriveStop(2, DeliveryUtc);
        shipment.CompleteStop(2, DeliveryUtc.AddMinutes(30));
        shipment.MarkDelivered();
        return shipment;
    }

    private static Carrier EligibleCarrier() =>
        new(Guid.NewGuid(), "Road Runner", true, new DateOnly(2027, 1, 1), [EquipmentType.DryVan]);
}
