using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RouteBridge.Application.Operations;
using RouteBridge.Domain.Shipments;
using RouteBridge.Infrastructure.Persistence;
using Xunit;

namespace RouteBridge.IntegrationTests;

public sealed class Phase7ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _client;

    public Phase7ApiTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task EligibilityReturnsEveryCarrierWithStableReasons()
    {
        var shipment = await CreateReadyShipmentAsync();

        var candidates = await _client.GetFromJsonAsync<List<CarrierEligibilityDto>>(
            $"/api/shipments/{shipment.Id}/carrier-eligibility?businessDate=2026-08-02",
            JsonOptions, TestContext.Current.CancellationToken);

        Assert.NotNull(candidates);
        var eligible = Assert.Single(candidates, x => x.CarrierId == DevelopmentSeedIds.ActiveCarrier);
        Assert.True(eligible.IsEligible);
        Assert.Empty(eligible.ReasonCodes);

        var inactive = Assert.Single(candidates, x => x.CarrierId == DevelopmentSeedIds.InactiveCarrier);
        Assert.False(inactive.IsEligible);
        Assert.Contains("CarrierInactive", inactive.ReasonCodes);
        Assert.Contains("InsuranceExpired", inactive.ReasonCodes);
    }

    [Fact]
    public async Task TenderRejectRetenderAcceptAndCancelArePersisted()
    {
        var shipment = await CreateReadyShipmentAsync();
        var tender = new TenderCarrierRequest
        {
            CarrierId = DevelopmentSeedIds.ActiveCarrier,
            BusinessDate = new DateOnly(2026, 8, 2),
        };

        var first = await PostAsync($"/api/shipments/{shipment.Id}/assignments", tender);
        var firstAssignment = Assert.Single(first.Assignments);
        Assert.Equal(AssignmentStatus.Tendered, firstAssignment.Status);

        var rejected = await PostAsync(
            $"/api/shipments/{shipment.Id}/assignments/{firstAssignment.Id}/actions/reject");
        Assert.Equal(AssignmentStatus.Rejected, rejected.Assignments[0].Status);

        var second = await PostAsync($"/api/shipments/{shipment.Id}/assignments", tender);
        var current = Assert.Single(second.Assignments, x => x.Status == AssignmentStatus.Tendered);
        var accepted = await PostAsync(
            $"/api/shipments/{shipment.Id}/assignments/{current.Id}/actions/accept");
        Assert.Equal(ShipmentStatus.Assigned, accepted.Status);

        var cancelled = await PostAsync(
            $"/api/shipments/{shipment.Id}/assignments/{current.Id}/actions/cancel");
        Assert.Equal(ShipmentStatus.ReadyForAssignment, cancelled.Status);
        Assert.Equal(AssignmentStatus.Cancelled,
            Assert.Single(cancelled.Assignments, x => x.Id == current.Id).Status);
    }

    [Fact]
    public async Task IneligibleCarrierCannotBeTendered()
    {
        var shipment = await CreateReadyShipmentAsync();
        using var response = await _client.PostAsJsonAsync(
            $"/api/shipments/{shipment.Id}/assignments",
            new TenderCarrierRequest
            {
                CarrierId = DevelopmentSeedIds.InactiveCarrier,
                BusinessDate = new DateOnly(2026, 8, 2),
            }, JsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(
            JsonOptions, TestContext.Current.CancellationToken);
        Assert.True(problem.GetProperty("errors").TryGetProperty("CarrierIneligible", out _));
    }

    private async Task<ShipmentDetailDto> CreateReadyShipmentAsync()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/shipments",
            new CreateShipmentRequest
            {
                ReferenceNumber = $"P7-{Guid.NewGuid():N}"[..20],
                CustomerId = DevelopmentSeedIds.Customer,
                EquipmentType = EquipmentType.Refrigerated,
                CustomerCharge = 3200m,
                CarrierPay = 2600m,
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
            }, JsonOptions, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken))!;
    }

    private async Task<ShipmentDetailDto> PostAsync<T>(string path, T body)
    {
        var response = await _client.PostAsJsonAsync(
            path, body, JsonOptions, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken))!;
    }

    private async Task<ShipmentDetailDto> PostAsync(string path)
    {
        var response = await _client.PostAsync(path, null, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ShipmentDetailDto>(
            JsonOptions, TestContext.Current.CancellationToken))!;
    }
}
