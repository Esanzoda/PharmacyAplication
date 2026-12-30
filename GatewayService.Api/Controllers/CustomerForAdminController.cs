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
[Authorize(Roles = $"{nameof(Position.AdminPharmacy)},{nameof(Role.BossPharmacy)}")]
public class CustomerForAdminController(ICustomerForAdmin customerForAdmin) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CustomerResponse>>> GetAll(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await customerForAdmin.GetAll(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<CustomerResponse>> GetByPhone(string phone,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await customerForAdmin.GetByPhone(pharmacyId, phone, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<CustomerResponse>>> GetByName(string name,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await customerForAdmin.GetByName(pharmacyId, name, paginationRequest);
        return Ok(response);
    }
}