using Microsoft.EntityFrameworkCore;
using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Customers;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Infrastructure.Persistence;

public static class DevelopmentSeedIds
{
    public static readonly Guid Customer = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid ActiveCarrier = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid InactiveCarrier = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static readonly Guid DraftShipment = Guid.Parse("30000000-0000-0000-0000-000000000001");
    public static readonly Guid ReadyShipment = Guid.Parse("30000000-0000-0000-0000-000000000002");
}

public sealed class DevelopmentDataSeeder(RouteBridgeDbContext dbContext)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Customers.AnyAsync(
                x => x.Id == DevelopmentSeedIds.Customer, cancellationToken))
        {
            dbContext.Customers.Add(new Customer(
                DevelopmentSeedIds.Customer, "Acme Foods"));
        }

        if (!await dbContext.Carriers.AnyAsync(
                x => x.Id == DevelopmentSeedIds.ActiveCarrier, cancellationToken))
        {
            dbContext.Carriers.Add(new Carrier(
                    DevelopmentSeedIds.ActiveCarrier,
                    "Northstar Transport",
                    true,
                    new DateOnly(2030, 12, 31),
                    [EquipmentType.DryVan, EquipmentType.Refrigerated],
                    "MC100001"));
        }

        if (!await dbContext.Carriers.AnyAsync(
                x => x.Id == DevelopmentSeedIds.InactiveCarrier, cancellationToken))
        {
            dbContext.Carriers.Add(new Carrier(
                    DevelopmentSeedIds.InactiveCarrier,
                    "Legacy Freight",
                    false,
                    new DateOnly(2025, 12, 31),
                    [EquipmentType.DryVan],
                    "MC100002"));
        }

        if (!await dbContext.Shipments.AnyAsync(
                x => x.Id == DevelopmentSeedIds.DraftShipment, cancellationToken))
        {
            var draft = new Shipment(
                DevelopmentSeedIds.DraftShipment, "RB-1001", EquipmentType.DryVan, 2450m, 1950m,
                DevelopmentSeedIds.Customer);
            draft.AddStop(StopType.Pickup, new DateTime(2026, 8, 3, 13, 0, 0, DateTimeKind.Utc));
            draft.AddStop(StopType.Delivery, new DateTime(2026, 8, 4, 15, 0, 0, DateTimeKind.Utc));

            dbContext.Shipments.Add(draft);
        }

        if (!await dbContext.Shipments.AnyAsync(
                x => x.Id == DevelopmentSeedIds.ReadyShipment, cancellationToken))
        {
            var ready = new Shipment(
                DevelopmentSeedIds.ReadyShipment, "RB-1002", EquipmentType.Refrigerated, 3200m, 2600m,
                DevelopmentSeedIds.Customer);
            ready.AddStop(StopType.Pickup, new DateTime(2026, 8, 5, 12, 0, 0, DateTimeKind.Utc));
            ready.AddStop(StopType.Delivery, new DateTime(2026, 8, 6, 18, 0, 0, DateTimeKind.Utc));
            ready.AddCharge(new ShipmentCharge(ChargeType.Lumper, 150m, 150m));
            ready.MarkReadyForAssignment();

            dbContext.Shipments.Add(ready);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
