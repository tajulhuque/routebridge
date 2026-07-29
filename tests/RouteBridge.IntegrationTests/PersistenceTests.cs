using Microsoft.EntityFrameworkCore;
using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Customers;
using RouteBridge.Domain.Shipments;
using RouteBridge.Infrastructure.Persistence;
using Xunit;

namespace RouteBridge.IntegrationTests;

public sealed class PersistenceTests(SqlServerDatabaseFixture database)
    : IClassFixture<SqlServerDatabaseFixture>
{
    [Fact]
    public async Task ShipmentAggregateRoundTripsWithUtcTimesAndMoney()
    {
        var customerId = Guid.NewGuid();
        var carrier = new Carrier(
            Guid.NewGuid(), "Test Carrier", true, new DateOnly(2030, 1, 1),
            [EquipmentType.DryVan], "MC900001");
        var shipment = new Shipment(
            Guid.NewGuid(), Reference(), EquipmentType.DryVan, 2500.25m, 1900.10m,
            customerId);
        shipment.AddStop(StopType.Pickup, Utc(2026, 8, 1, 12));
        shipment.AddStop(StopType.Delivery, Utc(2026, 8, 2, 16));
        shipment.AddCharge(new ShipmentCharge(ChargeType.Lumper, 150.75m, 125.50m));
        shipment.AddDocument(new ShipmentDocument(
            DocumentType.RateConfirmation, "rate.pdf", $"rates/{Guid.NewGuid():N}", Utc(2026, 7, 30, 10)));
        shipment.MarkReadyForAssignment();
        var assignment = shipment.Tender(carrier, new DateOnly(2026, 7, 30), Utc(2026, 7, 30, 11));
        shipment.AcceptTender(assignment, Utc(2026, 7, 30, 12));

        await using (var context = database.CreateContext())
        {
            context.Add(new Customer(customerId, "Test Customer"));
            context.Add(carrier);
            context.Add(shipment);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        await using var verification = database.CreateContext();
        var reloaded = await verification.Shipments
            .Include(x => x.Stops)
            .Include(x => x.Assignments)
            .Include(x => x.Charges)
            .Include(x => x.Documents)
            .SingleAsync(x => x.Id == shipment.Id, TestContext.Current.CancellationToken);

        Assert.Equal(ShipmentStatus.Assigned, reloaded.Status);
        Assert.Equal(2, reloaded.Stops.Count);
        Assert.Single(reloaded.Assignments);
        Assert.Equal(150.75m, Assert.Single(reloaded.Charges).CustomerAmount);
        Assert.Equal(DateTimeKind.Utc, Assert.Single(reloaded.Documents).UploadedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, reloaded.Stops[0].ScheduledUtc.Kind);
    }

    [Fact]
    public async Task ShipmentRowVersionRejectsAStaleWorkflowUpdate()
    {
        var id = Guid.NewGuid();
        await using (var setup = database.CreateContext())
        {
            var shipment = new Shipment(id, Reference(), EquipmentType.Flatbed, 1000m, 800m);
            shipment.AddStop(StopType.Pickup, Utc(2026, 9, 1, 12));
            shipment.AddStop(StopType.Delivery, Utc(2026, 9, 2, 12));
            setup.Add(shipment);
            await setup.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        await using var first = database.CreateContext();
        await using var stale = database.CreateContext();
        var firstCopy = await first.Shipments.Include(x => x.Stops).SingleAsync(
            x => x.Id == id, TestContext.Current.CancellationToken);
        var staleCopy = await stale.Shipments.Include(x => x.Stops).SingleAsync(
            x => x.Id == id, TestContext.Current.CancellationToken);
        firstCopy.MarkReadyForAssignment();
        staleCopy.MarkReadyForAssignment();

        await first.SaveChangesAsync(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => stale.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DevelopmentSeedIsDeterministicAndIdempotent()
    {
        await using (var first = database.CreateContext())
        {
            var seeder = new DevelopmentDataSeeder(first);
            await seeder.SeedAsync(TestContext.Current.CancellationToken);
            await seeder.SeedAsync(TestContext.Current.CancellationToken);
        }

        await using var verification = database.CreateContext();
        Assert.Equal(1, await verification.Customers.CountAsync(
            x => x.Id == DevelopmentSeedIds.Customer, TestContext.Current.CancellationToken));
        Assert.Equal(1, await verification.Carriers.CountAsync(
            x => x.Id == DevelopmentSeedIds.ActiveCarrier, TestContext.Current.CancellationToken));
        Assert.Equal(1, await verification.Shipments.CountAsync(
            x => x.Id == DevelopmentSeedIds.ReadyShipment, TestContext.Current.CancellationToken));
    }

    private static DateTime Utc(int year, int month, int day, int hour) =>
        new(year, month, day, hour, 0, 0, DateTimeKind.Utc);

    private static string Reference() => $"RB-{Guid.NewGuid():N}"[..30];
}
