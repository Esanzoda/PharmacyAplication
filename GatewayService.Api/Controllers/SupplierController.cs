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
public class SupplierController(ISupplier supplier) : ControllerBase
{
    [Authorize(Roles = nameof(Role.Admin))]
    [HttpPost]
    public async Task<ActionResult<SupplierResponse>> Add(
        SupplierRequest request)
    {
        var response = await supplier.Add(request);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Supplier))]
    [HttpPut]
    public async Task<ActionResult<SupplierResponse>> Update(
        [FromQuery] UpdateSupplierRequest request)
    {
        var id = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await supplier.Update(id, request);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Supplier))]
    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateEmail(
        [FromQuery] UpdateEmailRequest newEmail)
    {
        var id = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await supplier.UpdateEmail(id, newEmail);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Supplier))]
    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateVehicleType(
        [FromQuery] VehicleType newVehicleType)
    {
        var id = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await supplier.UpdateVehicleType(id, newVehicleType);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Supplier))]
    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdatePassword(
        [FromQuery] UpdatePasswordRequest updatePasswordRequest)
    {
        var id = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await supplier.UpdatePassword(id, updatePasswordRequest);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Admin))]
    [HttpDelete]
    public async Task<ActionResult<string>> Delete(long id)
    {
        var response = await supplier.Delete(id);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Admin))]
    [HttpGet]
    public async Task<ActionResult<List<SupplierResponse>>> Get(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response = await supplier.Get(paginationRequest);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Admin))]
    [HttpGet]
    public async Task<ActionResult<SupplierResponse>> GetById(long id)
    {
        var response = await supplier.GetById(id);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Supplier))]
    [HttpGet]
    public async Task<ActionResult<SupplierResponse>> GetByInformation()
    {
        var id = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await supplier.GetById(id);
        return Ok(response);
    }
}