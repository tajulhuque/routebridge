using RouteBridge.Domain.Shipments;

namespace RouteBridge.Application.Persistence;

public interface IShipmentRepository
{
    Task<Shipment?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Shipment>> ListAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Shipment> Items, int TotalCount)> SearchAsync(
        string? search,
        ShipmentStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<bool> ReferenceNumberExistsAsync(string referenceNumber, CancellationToken cancellationToken = default);
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default);
}
