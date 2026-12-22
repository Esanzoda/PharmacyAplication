using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.ApiClient.Clients.IPharmacyApi;
using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;


namespace GatewayService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Roles = nameof(Role.Employee))]
public class EmployeeController(IEmployeeEndpoint employeeEndpoint) : ControllerBase
{
    [HttpPut]
    public async Task<ActionResult<OrderStatus>> UpdateOrderStatus(long orderId,
        OrderStatus newOrderStatus)
    {
        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await employeeEndpoint.UpdateOrderStatus(employeeId, pharmacyId, orderId, newOrderStatus);
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<EmployeeResponse>> Update([FromQuery] UpdateEmployeeRequest request)
    {
        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeEndpoint.Update(employeeId, request, pharmacyId);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<EmployeeResponse>> UpdateEmail([FromQuery] UpdateEmailRequest request)
    {
        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeEndpoint.UpdateEmail(employeeId, request, pharmacyId);
        return Ok(response);
    }


    [HttpGet]
    public async Task<ActionResult<EmployeeResponse>> GetInformation()
    {
        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeEndpoint.GetInformation(employeeId, pharmacyId);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(string oldPassword,
        string newPassword)
    {
        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await employeeEndpoint.UpdatePassword(employeeId, pharmacyId, oldPassword, newPassword);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForPharmacy>>> GetOrders(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeEndpoint.GetOrders(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<OrderResponseForPharmacy>> GetOrderById(
        long orderId)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeEndpoint.GetOrderById(pharmacyId, orderId);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseForPharmacy>>> GetOrdersByStatus(OrderStatus orderStatus,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await employeeEndpoint.GetOrderByStatus(pharmacyId, orderStatus, paginationRequest);
        return Ok(response);
    }
}