using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Api.Application.CQRS.Supplier.Commands;
using PharmacyService.Api.Application.CQRS.Supplier.Queries;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class SupplierController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<SupplierResponse>> Add(SupplierRequest request)
    {
        var response = await mediator.Send(new CreateSupplierCommand(request));
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<SupplierResponse>> Update(long id,
        [FromQuery] UpdateSupplierRequest request)
    {
        var response = await mediator.Send(new UpdateSupplierCommand(id, request));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateEmail(long id,
        [FromQuery] UpdateEmailRequest newEmail)
    {
        var response = await mediator.Send(new UpdateEmailCommand(id, newEmail));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<SupplierResponse>> UpdateVehicleType(long id,
        [FromQuery] VehicleType vehicleType)
    {
        var response = await mediator.Send(new UpdateVehicleTypeCommand(id, vehicleType));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(long id,
        [FromQuery] UpdatePasswordRequest updatePasswordRequest)
    {
        var response = await mediator.Send(new UpdateSupplierPasswordCommand(id, updatePasswordRequest));
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<string>> Delete(long id)
    {
        var response = await mediator.Send(new DeleteSupplierCommand(id));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<SupplierResponse>>> Get([FromQuery] PaginationRequest paginationRequest)
    {
        var response = await mediator.Send(new GetSuppliersQuery(paginationRequest));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<SupplierResponse>> GetById(long id)
    {
        var response = await mediator.Send(new GetSupplierByIdQuery(id));
        return Ok(response);
    }
}