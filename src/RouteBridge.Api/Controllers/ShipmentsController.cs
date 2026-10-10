using Microsoft.AspNetCore.Mvc;
using RouteBridge.Application.Operations;

namespace RouteBridge.Api.Controllers;

[ApiController]
[Route("api/shipments")]
[Produces("application/json")]
public sealed class ShipmentsController(OperationsService operations) : ControllerBase
{
    [HttpPost("{id:guid}/stops/{sequence:int}/actions/{action}")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<ShipmentDetailDto> ExecuteStop(Guid id, int sequence, string action,
        ExecutionRequest request, CancellationToken cancellationToken) =>
        operations.ExecuteAsync(id, sequence, action, request, cancellationToken);

    [HttpPost("{id:guid}/execution/{action}")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<ShipmentDetailDto> ExecuteShipment(Guid id, string action,
        ExecutionRequest request, CancellationToken cancellationToken) =>
        operations.ExecuteAsync(id, null, action, request, cancellationToken);

    [HttpGet]
    [ProducesResponseType<PagedResult<ShipmentSummaryDto>>(StatusCodes.Status200OK)]
    public Task<PagedResult<ShipmentSummaryDto>> List(
        [FromQuery] ShipmentListRequest request,
        CancellationToken cancellationToken) =>
        operations.ListShipmentsAsync(request, cancellationToken);

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<ShipmentDetailDto> Get(Guid id, CancellationToken cancellationToken) =>
        operations.GetShipmentAsync(id, cancellationToken);

    [HttpPost]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShipmentDetailDto>> Create(
        CreateShipmentRequest request,
        CancellationToken cancellationToken)
    {
        var shipment = await operations.CreateShipmentAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = shipment.Id }, shipment);
    }

    [HttpPost("{id:guid}/stops")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> AddStop(
        Guid id, CreateStopRequest request, CancellationToken cancellationToken) =>
        operations.AddStopAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}/stops/{sequence:int}")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> RemoveStop(
        Guid id, int sequence, CancellationToken cancellationToken) =>
        operations.RemoveStopAsync(id, sequence, cancellationToken);

    [HttpPost("{id:guid}/charges")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> AddCharge(
        Guid id, AddChargeRequest request, CancellationToken cancellationToken) =>
        operations.AddChargeAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/actions/ready-for-assignment")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> MarkReady(Guid id, CancellationToken cancellationToken) =>
        operations.MarkReadyAsync(id, cancellationToken);

    [HttpPost("{id:guid}/actions/cancel")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> Cancel(Guid id, CancellationToken cancellationToken) =>
        operations.CancelAsync(id, cancellationToken);

    [HttpGet("{id:guid}/carrier-eligibility")]
    [ProducesResponseType<IReadOnlyList<CarrierEligibilityDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CarrierEligibilityDto>> GetCarrierEligibility(
        Guid id, [FromQuery] DateOnly businessDate, CancellationToken cancellationToken) =>
        operations.ListCarrierEligibilityAsync(id, businessDate, cancellationToken);

    [HttpPost("{id:guid}/assignments")]
    [ProducesResponseType<ShipmentDetailDto>(StatusCodes.Status200OK)]
    public Task<ShipmentDetailDto> TenderCarrier(
        Guid id, TenderCarrierRequest request, CancellationToken cancellationToken) =>
        operations.TenderCarrierAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/assignments/{assignmentId:guid}/actions/accept")]
    public Task<ShipmentDetailDto> AcceptTender(
        Guid id, Guid assignmentId, CancellationToken cancellationToken) =>
        operations.AcceptTenderAsync(id, assignmentId, cancellationToken);

    [HttpPost("{id:guid}/assignments/{assignmentId:guid}/actions/reject")]
    public Task<ShipmentDetailDto> RejectTender(
        Guid id, Guid assignmentId, CancellationToken cancellationToken) =>
        operations.RejectTenderAsync(id, assignmentId, cancellationToken);

    [HttpPost("{id:guid}/assignments/{assignmentId:guid}/actions/cancel")]
    public Task<ShipmentDetailDto> CancelAssignment(
        Guid id, Guid assignmentId, CancellationToken cancellationToken) =>
        operations.CancelAssignmentAsync(id, assignmentId, cancellationToken);
}
