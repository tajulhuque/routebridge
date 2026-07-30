using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RouteBridge.Application.Operations;
using RouteBridge.Domain.Shipments;
using RouteBridge.Infrastructure.Persistence;
using Xunit;

namespace RouteBridge.IntegrationTests;

public sealed class Phase4ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public Phase4ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task DemoProfileSeedsDashboardAndReferenceData()
    {
        var customers = await _client.GetFromJsonAsync<List<CustomerDto>>(
            "/api/customers", JsonOptions, TestContext.Current.CancellationToken);
        var carriers = await _client.GetFromJsonAsync<List<CarrierDto>>(
            "/api/carriers", JsonOptions, TestContext.Current.CancellationToken);
        var dashboard = await _client.GetFromJsonAsync<DashboardDto>(
            "/api/dashboard", JsonOptions, TestContext.Current.CancellationToken);

        Assert.Contains(customers!, x => x.Id == DevelopmentSeedIds.Customer);
        Assert.Equal(2, carriers!.Count);
        Assert.NotNull(dashboard);
        Assert.True(dashboard.TotalShipments >= 2);
        Assert.True(dashboard.ReadyForAssignment >= 1);
    }

    [Fact]
    public async Task CreateReadyShipmentReturnsCreatedAndPersistsIt()
    {
        var reference = $"RB-{Guid.NewGuid():N}"[..20];
        var request = new CreateShipmentRequest
        {
            ReferenceNumber = reference,
            CustomerId = DevelopmentSeedIds.Customer,
            EquipmentType = EquipmentType.DryVan,
            CustomerCharge = 2500m,
            CarrierPay = 1900m,
            ReadyForAssignment = true,
            Stops =
            [
                new CreateStopRequest
                {
                    Type = StopType.Pickup,
                    ScheduledUtc = new DateTime(2026, 9, 1, 12, 0, 0, DateTimeKind.Utc),
                },
                new CreateStopRequest
                {
                    Type = StopType.Delivery,
                    ScheduledUtc = new DateTime(2026, 9, 2, 12, 0, 0, DateTimeKind.Utc),
                },
            ],
        };

        using var response = await _client.PostAsJsonAsync(
            "/api/shipments", request, JsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal(ShipmentStatus.ReadyForAssignment, created.Status);
        Assert.Equal(2, created.Stops.Count);

        var stored = await _client.GetFromJsonAsync<ShipmentDetailDto>(
            $"/api/shipments/{created.Id}", JsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(reference, stored!.ReferenceNumber);
    }

    [Fact]
    public async Task DraftCanBeEditedChargedAndMarkedReady()
    {
        var create = new CreateShipmentRequest
        {
            ReferenceNumber = $"EDIT-{Guid.NewGuid():N}"[..20],
            CustomerId = DevelopmentSeedIds.Customer,
            EquipmentType = EquipmentType.Refrigerated,
            CustomerCharge = 3000m,
            CarrierPay = 2400m,
            Stops =
            [
                new CreateStopRequest
                {
                    Type = StopType.Pickup,
                    ScheduledUtc = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc),
                },
            ],
        };
        var createdResponse = await _client.PostAsJsonAsync(
            "/api/shipments", create, JsonOptions, TestContext.Current.CancellationToken);
        var created = await createdResponse.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken);

        using var stopResponse = await _client.PostAsJsonAsync(
            $"/api/shipments/{created!.Id}/stops",
            new CreateStopRequest
            {
                Type = StopType.Delivery,
                ScheduledUtc = new DateTime(2026, 10, 2, 12, 0, 0, DateTimeKind.Utc),
            },
            JsonOptions,
            TestContext.Current.CancellationToken);
        using var chargeResponse = await _client.PostAsJsonAsync(
            $"/api/shipments/{created.Id}/charges",
            new AddChargeRequest
            {
                Type = ChargeType.Lumper,
                CustomerAmount = 150m,
                CarrierAmount = 125m,
            },
            JsonOptions,
            TestContext.Current.CancellationToken);
        using var readyResponse = await _client.PostAsync(
            $"/api/shipments/{created.Id}/actions/ready-for-assignment",
            null,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, stopResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, chargeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readyResponse.StatusCode);
        var ready = await readyResponse.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(ShipmentStatus.ReadyForAssignment, ready!.Status);
        Assert.Equal(3150m, ready.InvoiceableAmount);
    }

    [Fact]
    public async Task InvalidReadyTransitionReturnsStableBusinessError()
    {
        var create = new CreateShipmentRequest
        {
            ReferenceNumber = $"BAD-{Guid.NewGuid():N}"[..20],
            CustomerId = DevelopmentSeedIds.Customer,
            EquipmentType = EquipmentType.Flatbed,
            CustomerCharge = 1000m,
            CarrierPay = 800m,
            Stops =
            [
                new CreateStopRequest
                {
                    Type = StopType.Pickup,
                    ScheduledUtc = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc),
                },
            ],
        };
        var createdResponse = await _client.PostAsJsonAsync(
            "/api/shipments", create, JsonOptions, TestContext.Current.CancellationToken);
        var created = await createdResponse.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken);

        using var response = await _client.PostAsync(
            $"/api/shipments/{created!.Id}/actions/ready-for-assignment",
            null,
            TestContext.Current.CancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(
            JsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(problem.GetProperty("errors").TryGetProperty(
            "PickupAndDeliveryRequired", out _));
    }

    [Fact]
    public async Task UnknownShipmentReturnsNotFoundProblem()
    {
        using var response = await _client.GetAsync(
            $"/api/shipments/{Guid.NewGuid()}",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
