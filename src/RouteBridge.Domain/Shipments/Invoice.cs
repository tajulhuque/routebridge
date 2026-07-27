namespace RouteBridge.Domain.Shipments;

public sealed record Invoice(DateTime InvoicedAtUtc, decimal CustomerAmount);
