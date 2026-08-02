using RouteBridge.Application.Persistence;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Application.Operations;

public sealed class OperationsService(
    ICustomerRepository customers,
    ICarrierRepository carriers,
    IShipmentRepository shipments,
    IUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyList<CustomerDto>> ListCustomersAsync(CancellationToken cancellationToken) =>
        (await customers.ListAsync(cancellationToken))
        .Select(x => new CustomerDto(x.Id, x.Name, x.IsActive))
        .ToList();

    public async Task<IReadOnlyList<CarrierDto>> ListCarriersAsync(CancellationToken cancellationToken) =>
        (await carriers.ListAsync(cancellationToken))
        .Select(x => new CarrierDto(
            x.Id, x.Name, x.MotorCarrierNumber, x.IsActive,
            x.InsuranceExpirationDate, x.EquipmentTypes.Order().ToList()))
        .ToList();

    public async Task<PagedResult<ShipmentSummaryDto>> ListShipmentsAsync(
        ShipmentListRequest request,
        CancellationToken cancellationToken)
    {
        var (items, totalCount) = await shipments.SearchAsync(
            request.Search, request.Status, request.Page, request.PageSize, cancellationToken);
        return new PagedResult<ShipmentSummaryDto>(
            items.Select(ToSummary).ToList(),
            request.Page,
            request.PageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)request.PageSize));
    }

    public async Task<ShipmentDetailDto> GetShipmentAsync(Guid id, CancellationToken cancellationToken) =>
        ToDetail(await RequireShipmentAsync(id, cancellationToken));

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken)
    {
        var all = await shipments.ListAsync(cancellationToken);
        var byStatus = Enum.GetValues<ShipmentStatus>()
            .ToDictionary(status => status, status => all.Count(x => x.Status == status));
        return new DashboardDto(
            all.Count,
            byStatus,
            byStatus[ShipmentStatus.ReadyForAssignment],
            byStatus[ShipmentStatus.Delivered],
            byStatus[ShipmentStatus.ReadyToInvoice]);
    }

    public async Task<ShipmentDetailDto> CreateShipmentAsync(
        CreateShipmentRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await customers.FindAsync(
            request.CustomerId ?? Guid.Empty, cancellationToken);
        if (customer is null)
            throw new ApplicationRuleException("CustomerNotFound", "The selected customer was not found.");
        if (!customer.IsActive)
            throw new ApplicationRuleException("CustomerInactive", "The selected customer is inactive.");

        var referenceNumber = request.ReferenceNumber.Trim();
        if (await shipments.ReferenceNumberExistsAsync(referenceNumber, cancellationToken))
            throw new ApplicationRuleException(
                "ReferenceNumberExists", "A shipment with this reference number already exists.");

        var shipment = new Shipment(
            Guid.NewGuid(), referenceNumber, request.EquipmentType,
            request.CustomerCharge, request.CarrierPay, customer.Id);
        foreach (var stop in request.Stops)
            shipment.AddStop(stop.Type, stop.ScheduledUtc);
        if (request.ReadyForAssignment)
            shipment.MarkReadyForAssignment();

        await shipments.AddAsync(shipment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDetail(shipment);
    }

    public Task<ShipmentDetailDto> AddStopAsync(
        Guid id, CreateStopRequest request, CancellationToken cancellationToken) =>
        ChangeShipmentAsync(id, shipment =>
        {
            shipment.AddStop(request.Type, request.ScheduledUtc);
        }, cancellationToken);

    public Task<ShipmentDetailDto> RemoveStopAsync(
        Guid id, int sequence, CancellationToken cancellationToken) =>
        ChangeShipmentAsync(id, shipment => shipment.RemoveStop(sequence), cancellationToken);

    public Task<ShipmentDetailDto> AddChargeAsync(
        Guid id, AddChargeRequest request, CancellationToken cancellationToken) =>
        ChangeShipmentAsync(id, shipment =>
            shipment.AddCharge(new ShipmentCharge(
                request.Type, request.CustomerAmount, request.CarrierAmount)), cancellationToken);

    public Task<ShipmentDetailDto> MarkReadyAsync(Guid id, CancellationToken cancellationToken) =>
        ChangeShipmentAsync(id, shipment => shipment.MarkReadyForAssignment(), cancellationToken);

    public Task<ShipmentDetailDto> CancelAsync(Guid id, CancellationToken cancellationToken) =>
        ChangeShipmentAsync(id, shipment => shipment.Cancel(), cancellationToken);

    private async Task<ShipmentDetailDto> ChangeShipmentAsync(
        Guid id,
        Action<Shipment> change,
        CancellationToken cancellationToken)
    {
        var shipment = await RequireShipmentAsync(id, cancellationToken);
        change(shipment);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDetail(shipment);
    }

    private async Task<Shipment> RequireShipmentAsync(Guid id, CancellationToken cancellationToken) =>
        await shipments.FindAsync(id, cancellationToken)
        ?? throw new ApplicationRuleException("ShipmentNotFound", "The shipment was not found.");

    private static ShipmentSummaryDto ToSummary(Shipment shipment) =>
        new(
            shipment.Id, shipment.ReferenceNumber, shipment.CustomerId,
            shipment.EquipmentType, shipment.Status, shipment.CustomerCharge,
            shipment.CarrierPay, shipment.Stops.Count);

    private static ShipmentDetailDto ToDetail(Shipment shipment) =>
        new(
            shipment.Id,
            shipment.ReferenceNumber,
            shipment.CustomerId,
            shipment.EquipmentType,
            shipment.Status,
            shipment.CustomerCharge,
            shipment.CarrierPay,
            shipment.InvoiceableAmount,
            shipment.Stops.OrderBy(x => x.Sequence)
                .Select(x => new StopDto(
                    x.Id, x.Sequence, x.Type, x.ScheduledUtc, x.Status,
                    x.ActualArrivalUtc, x.ActualDepartureUtc))
                .ToList(),
            shipment.Charges.Select(x => new ChargeDto(
                x.Id, x.Type, x.CustomerAmount, x.CarrierAmount)).ToList());
}
