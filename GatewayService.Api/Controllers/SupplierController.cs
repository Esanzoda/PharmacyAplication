using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.ApiClient.Clients.IPharmacyApi;
using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;

namespace GatewayService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Roles = nameof(Role.Admin))]
public class SupplierController(ISupplier supplier) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<SupplierResponse>> Add(
        SupplierRequest request)
    {
        var response = await supplier.Add(request);
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<SupplierResponse>> Update(long id,
        [FromQuery] UpdateSupplierRequest request)
    {
        var response = await supplier.Update(id, request);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateEmail(long id,
        [FromQuery] UpdateEmailRequest newEmail)
    {
        var response = await supplier.UpdateEmail(id, newEmail);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateVehicleType(long id,
        [FromQuery] VehicleType newVehicleType)
    {
        var response = await supplier.UpdateVehicleType(id, newVehicleType);
        return Ok(response);
    }


    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdatePassword(long id,
        [FromQuery] UpdatePasswordRequest updatePasswordRequest)
    {
        var response = await supplier.UpdatePassword(id, updatePasswordRequest);
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<string>> Delete(long id)
    {
        var response = await supplier.Delete(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<SupplierResponse>>> Get(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response = await supplier.Get(paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<SupplierResponse>> GetById(long id)
    {
        var response = await supplier.GetById(id);
        return Ok(response);
    }
}