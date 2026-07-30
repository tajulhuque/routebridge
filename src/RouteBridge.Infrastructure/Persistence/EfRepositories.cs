using Microsoft.EntityFrameworkCore;
using RouteBridge.Application.Persistence;
using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Customers;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Infrastructure.Persistence;

internal sealed class CustomerRepository(RouteBridgeDbContext dbContext) : ICustomerRepository
{
    public Task<Customer?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Customers.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Customers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
        await dbContext.Customers.AddAsync(customer, cancellationToken);
}

internal sealed class CarrierRepository(RouteBridgeDbContext dbContext) : ICarrierRepository
{
    public Task<Carrier?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Carriers.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Carrier>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Carriers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task AddAsync(Carrier carrier, CancellationToken cancellationToken = default) =>
        await dbContext.Carriers.AddAsync(carrier, cancellationToken);
}

internal sealed class ShipmentRepository(RouteBridgeDbContext dbContext) : IShipmentRepository
{
    public Task<Shipment?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Shipments
            .Include(x => x.Stops)
            .Include(x => x.Assignments)
            .Include(x => x.Charges)
            .Include(x => x.Documents)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Shipment>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Shipments
            .AsNoTracking()
            .Include(x => x.Stops)
            .Include(x => x.Assignments)
            .Include(x => x.Charges)
            .OrderByDescending(x => x.ReferenceNumber)
            .ToListAsync(cancellationToken);

    public Task<bool> ReferenceNumberExistsAsync(
        string referenceNumber,
        CancellationToken cancellationToken = default) =>
        dbContext.Shipments.AnyAsync(x => x.ReferenceNumber == referenceNumber, cancellationToken);

    public async Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default) =>
        await dbContext.Shipments.AddAsync(shipment, cancellationToken);
}
