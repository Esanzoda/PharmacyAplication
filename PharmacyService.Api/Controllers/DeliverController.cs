using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Api.Application.CQRS.Deliver.Commands;
using PharmacyService.Api.Application.CQRS.Deliver.Queries;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class DeliverController(
    IMediator mediator) : ControllerBase
{
    [HttpPut]
    public async Task<ActionResult<DeliverResponse>> Update(long deliverId,
        [FromQuery] UpdateDeliverRequest request)
    {
        var response = await mediator.Send(new UpdateDeliverCommand(deliverId, request));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<DeliverResponse>> UpdateEmail(long deliverId,
        [FromQuery] UpdateEmailRequest emailRequest)
    {
        var response = await mediator.Send(new UpdateDeliverEmailCommand(deliverId, emailRequest));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<DeliverResponse>> UpdateVehicleType(long deliverId,
        VehicleType newVehicleType)
    {
        var response = await mediator.Send(new UpdateDeliverVehicleTypeCommand(deliverId, newVehicleType));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(long deliverId,
        UpdatePasswordRequest updatePasswordRequest)
    {
        var response =
            await mediator.Send(new UpdateDeliverPasswordCommand(deliverId, updatePasswordRequest));
        return response;
    }

    [HttpPut]
    public async Task<ActionResult<OrderStatus>> UpdateOrderStatus(long deliverId, long orderId,
        DeliverUpdateOrderStatus newOrderStatus)
    {
        var response =
            await mediator.Send(new UpdateOrderStatusCommand(deliverId, orderId, newOrderStatus));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForDeliver>>> GetReadyToPickupOrders(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response =
            await mediator.Send(new GetOrdersByStatusReadyForPickupQuery(paginationRequest));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForDeliver>>> GetAcceptedOrders(long deliverId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response =
            await mediator.Send(new GetAcceptedOrdersCommand(deliverId, paginationRequest));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<OrderResponseForDeliver>> AcceptOrder(long deliverId, long orderId)
    {
        var response =
            await mediator.Send(new AcceptOrderCommand(orderId, deliverId));
        return Ok(response);
    }
}