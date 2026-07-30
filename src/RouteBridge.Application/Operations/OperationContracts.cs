using System.ComponentModel.DataAnnotations;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Application.Operations;

public sealed record CustomerDto(Guid Id, string Name, bool IsActive);

public sealed record CarrierDto(
    Guid Id,
    string Name,
    string? MotorCarrierNumber,
    bool IsActive,
    DateOnly InsuranceExpirationDate,
    IReadOnlyCollection<EquipmentType> EquipmentTypes);

public sealed record StopDto(
    Guid Id,
    int Sequence,
    StopType Type,
    DateTime ScheduledUtc,
    StopStatus Status,
    DateTime? ActualArrivalUtc,
    DateTime? ActualDepartureUtc);

public sealed record ChargeDto(
    Guid Id,
    ChargeType Type,
    decimal CustomerAmount,
    decimal CarrierAmount);

public sealed record ShipmentSummaryDto(
    Guid Id,
    string ReferenceNumber,
    Guid? CustomerId,
    EquipmentType EquipmentType,
    ShipmentStatus Status,
    decimal CustomerCharge,
    decimal CarrierPay,
    int StopCount);

public sealed record ShipmentDetailDto(
    Guid Id,
    string ReferenceNumber,
    Guid? CustomerId,
    EquipmentType EquipmentType,
    ShipmentStatus Status,
    decimal CustomerCharge,
    decimal CarrierPay,
    decimal InvoiceableAmount,
    IReadOnlyList<StopDto> Stops,
    IReadOnlyList<ChargeDto> Charges);

public sealed record DashboardDto(
    int TotalShipments,
    IReadOnlyDictionary<ShipmentStatus, int> ShipmentsByStatus,
    int ReadyForAssignment,
    int DeliveredMissingPod,
    int ReadyToInvoice);

public sealed class CreateShipmentRequest
{
    [Required, StringLength(30)]
    public string ReferenceNumber { get; init; } = "";

    [Required]
    public Guid? CustomerId { get; init; }

    public EquipmentType EquipmentType { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CustomerCharge { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CarrierPay { get; init; }

    [MinLength(1)]
    public IReadOnlyList<CreateStopRequest> Stops { get; init; } = [];

    public bool ReadyForAssignment { get; init; }
}

public sealed class CreateStopRequest
{
    public StopType Type { get; init; }
    public DateTime ScheduledUtc { get; init; }
}

public sealed class AddChargeRequest
{
    public ChargeType Type { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CustomerAmount { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CarrierAmount { get; init; }
}
