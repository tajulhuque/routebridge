using Microsoft.AspNetCore.Mvc;
using RouteBridge.Application.Operations;

namespace RouteBridge.Api.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class ReferenceDataController(OperationsService operations) : ControllerBase
{
    [HttpGet("customers")]
    [ProducesResponseType<IReadOnlyList<CustomerDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CustomerDto>> GetCustomers(CancellationToken cancellationToken) =>
        operations.ListCustomersAsync(cancellationToken);

    [HttpGet("carriers")]
    [ProducesResponseType<IReadOnlyList<CarrierDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CarrierDto>> GetCarriers(CancellationToken cancellationToken) =>
        operations.ListCarriersAsync(cancellationToken);

    [HttpGet("dashboard")]
    [ProducesResponseType<DashboardDto>(StatusCodes.Status200OK)]
    public Task<DashboardDto> GetDashboard(CancellationToken cancellationToken) =>
        operations.GetDashboardAsync(cancellationToken);
}
