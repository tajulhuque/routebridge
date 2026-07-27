using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public enum ChargeType { LineHaul, Detention, Lumper, Layover, TruckOrderedNotUsed, Other }

public sealed class ShipmentCharge
{
    public ShipmentCharge(ChargeType type, decimal customerAmount, decimal carrierAmount)
    {
        if (customerAmount < 0 || carrierAmount < 0)
            throw new DomainRuleException("ChargeAmountNegative", "Charge amounts cannot be negative.");
        Type = type;
        CustomerAmount = customerAmount;
        CarrierAmount = carrierAmount;
    }

    public ChargeType Type { get; }
    public decimal CustomerAmount { get; }
    public decimal CarrierAmount { get; }
}
