using RouteBridge.Domain.Shipments;

namespace RouteBridge.Application.Persistence;

public interface IShipmentRepository
{
    Task<Shipment?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default);
}
