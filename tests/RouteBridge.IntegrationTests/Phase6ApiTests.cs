using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RouteBridge.Application.Operations;
using RouteBridge.Domain.Shipments;
using Xunit;

namespace RouteBridge.IntegrationTests;

public sealed class Phase6ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public Phase6ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ShipmentListSupportsSearchAndStatusFiltering()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<ShipmentSummaryDto>>(
            "/api/shipments?search=1001&status=Draft",
            JsonOptions,
            TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        var shipment = Assert.Single(result.Items);
        Assert.Equal("RB-1001", shipment.ReferenceNumber);
        Assert.Equal(ShipmentStatus.Draft, shipment.Status);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task ShipmentListReturnsStablePaginationMetadata()
    {
        var firstPage = await _client.GetFromJsonAsync<PagedResult<ShipmentSummaryDto>>(
            "/api/shipments?page=1&pageSize=1",
            JsonOptions,
            TestContext.Current.CancellationToken);
        var secondPage = await _client.GetFromJsonAsync<PagedResult<ShipmentSummaryDto>>(
            "/api/shipments?page=2&pageSize=1",
            JsonOptions,
            TestContext.Current.CancellationToken);

        Assert.NotNull(firstPage);
        Assert.NotNull(secondPage);
        Assert.Single(firstPage.Items);
        Assert.Single(secondPage.Items);
        Assert.True(firstPage.TotalCount >= 2);
        Assert.True(firstPage.TotalPages >= 2);
        Assert.NotEqual(firstPage.Items[0].Id, secondPage.Items[0].Id);
    }

    [Fact]
    public async Task ShipmentListRejectsAnOversizedPage()
    {
        using var response = await _client.GetAsync(
            "/api/shipments?pageSize=101",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
