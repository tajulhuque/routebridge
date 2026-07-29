using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public enum ChargeType { LineHaul, Detention, Lumper, Layover, TruckOrderedNotUsed, Other }

public sealed class ShipmentCharge
{
    private ShipmentCharge()
    {
    }

    public ShipmentCharge(ChargeType type, decimal customerAmount, decimal carrierAmount)
        : this(Guid.NewGuid(), type, customerAmount, carrierAmount)
    {
    }

    internal ShipmentCharge(Guid id, ChargeType type, decimal customerAmount, decimal carrierAmount)
    {
        if (customerAmount < 0 || carrierAmount < 0)
            throw new DomainRuleException("ChargeAmountNegative", "Charge amounts cannot be negative.");
        Id = id;
        Type = type;
        CustomerAmount = customerAmount;
        CarrierAmount = carrierAmount;
    }

    public Guid Id { get; }
    public ChargeType Type { get; }
    public decimal CustomerAmount { get; }
    public decimal CarrierAmount { get; }
}
