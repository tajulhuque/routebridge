using RouteBridge.Domain.Carriers;

namespace RouteBridge.Application.Persistence;

public interface ICarrierRepository
{
    Task<Carrier?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Carrier>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Carrier carrier, CancellationToken cancellationToken = default);
}
