using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Api.Application.CQRS.Employee.Commands;
using PharmacyService.Api.Application.CQRS.Employee.Queries;
using PharmacyService.Api.Application.CQRS.Order.Queries;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class EmployeeController(IMediator mediator) : ControllerBase
{
    [HttpPut]
    public async Task<ActionResult<OrderStatus>> UpdateOrderStatus(long employeeId,
        long orderId,
        long pharmacyId,
        OrderStatus newOrderStatus)
    {
        var response =
            await mediator.Send(new UpdateOrderStatusCommand(employeeId, pharmacyId, orderId, newOrderStatus));
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<EmployeeResponse>> Update(long employeeId,
        [FromQuery] UpdateEmployeeRequest request,
        long pharmacyId)
    {
        var response = await mediator.Send(new UpdateEmployeeCommand(pharmacyId, employeeId, request));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<EmployeeResponse>> UpdateEmail(long pharmacyId,
        [FromQuery] UpdateEmailRequest request)
    {
        var response = await mediator.Send(new UpdateEmployeeEmailCommand(pharmacyId, request));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<EmployeeResponse>> GetInformation(long employeeId, long pharmacyId)
    {
        var response = await mediator.Send(new GetEmployeeByIdQuery(pharmacyId, employeeId));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(long employeeId,
        long pharmacyId,
        string oldPassword,
        string newPassword)
    {
        var response =
            await mediator.Send(new UpdateEmployeePasswordCommand(employeeId, pharmacyId, oldPassword, newPassword));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForPharmacy>>> GetOrders(
        long pharmacyId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response =
            await mediator.Send(new GetPharmacyOrdersQuery(pharmacyId, paginationRequest));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<OrderResponseForPharmacy>> GetOrderById(
        long pharmacyId,
        long orderId)
    {
        var response =
            await mediator.Send(new GetPharmacyOrderByIdQuery(pharmacyId, orderId));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForPharmacy>>> GetOrderByStatus(
        long pharmacyId,
        OrderStatus orderStatus,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response =
            await mediator.Send(new GetPharmacyOrdersByStatusQuery(pharmacyId, orderStatus, paginationRequest));
        return Ok(response);
    }
}