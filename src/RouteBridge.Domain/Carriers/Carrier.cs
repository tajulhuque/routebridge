using RouteBridge.Domain.Common;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Domain.Carriers;

public enum CarrierEligibilityReason
{
    CarrierInactive,
    InsuranceExpired,
    EquipmentNotSupported,
}

public sealed record CarrierEligibility(bool IsEligible, IReadOnlyList<CarrierEligibilityReason> Reasons);

public sealed class Carrier
{
    private readonly HashSet<EquipmentType> _equipmentTypes;

    private Carrier()
    {
        Name = null!;
        _equipmentTypes = [];
    }

    public Carrier(Guid id, string name, bool isActive, DateOnly insuranceExpirationDate,
        IEnumerable<EquipmentType> equipmentTypes, string? motorCarrierNumber = null)
    {
        if (id == Guid.Empty)
            throw new DomainRuleException("CarrierIdRequired", "A carrier identifier is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("CarrierNameRequired", "Carrier name is required.");
        if (motorCarrierNumber is not null && string.IsNullOrWhiteSpace(motorCarrierNumber))
            throw new DomainRuleException("MotorCarrierNumberInvalid", "A motor-carrier number cannot be blank.");
        Id = id;
        Name = name.Trim();
        MotorCarrierNumber = motorCarrierNumber?.Trim();
        IsActive = isActive;
        InsuranceExpirationDate = insuranceExpirationDate;
        _equipmentTypes = equipmentTypes.ToHashSet();
    }

    public Guid Id { get; }
    public string Name { get; }
    public string? MotorCarrierNumber { get; }
    public bool IsActive { get; private set; }
    public DateOnly InsuranceExpirationDate { get; private set; }
    public IReadOnlySet<EquipmentType> EquipmentTypes => _equipmentTypes;

    public CarrierEligibility EvaluateEligibility(EquipmentType requiredEquipment, DateOnly businessDate)
    {
        var reasons = new List<CarrierEligibilityReason>();
        if (!IsActive) reasons.Add(CarrierEligibilityReason.CarrierInactive);
        if (InsuranceExpirationDate < businessDate) reasons.Add(CarrierEligibilityReason.InsuranceExpired);
        if (!_equipmentTypes.Contains(requiredEquipment)) reasons.Add(CarrierEligibilityReason.EquipmentNotSupported);
        return new CarrierEligibility(reasons.Count == 0, reasons);
    }
}
