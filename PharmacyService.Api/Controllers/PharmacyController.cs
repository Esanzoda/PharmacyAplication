using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Api.Application.CQRS.Pharmacy.Commands;
using PharmacyService.Api.Application.CQRS.Pharmacy.Queries;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;

namespace PharmacyService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class PharmacyController(IMediator mediator) : ControllerBase
{
    [HttpPatch]
    public async Task<ActionResult<PharmacyResponse>> Update(long id,
        [FromQuery] UpdatePharmacyRequest updatePharmacyRequest)
    {
        var response = await mediator.Send(new UpdatePharmacyCommand(id, updatePharmacyRequest));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<PharmacyResponse>> GetInformation(long id)
    {
        var response = await mediator.Send(new GetPharmacyByIdQuery(id));
        return Ok(response);
    }
}