namespace RouteBridge.Domain.Shipments;

public enum ShipmentStatus
{
    Draft,
    ReadyForAssignment,
    Assigned,
    InTransit,
    Delivered,
    ReadyToInvoice,
    Invoiced,
    Cancelled,
}
