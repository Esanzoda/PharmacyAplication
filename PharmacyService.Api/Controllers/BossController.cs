using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Commands;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Queries;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;

namespace PharmacyService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class BossController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BossPharmacyResponse>> Add(BossPharmacyRequest bossPharmacyRequest)
    {
        var response = await mediator.Send(new CreateBossPharmacyCommand(bossPharmacyRequest));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<BossPharmacyResponse>> Update(long id,
        [FromQuery] UpdateBossPharmacyRequest bossPharmacyRequest)
    {
        var response = await mediator.Send(new UpdateBossPharmacyCommand(id, bossPharmacyRequest));
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(long id,
        [FromQuery] UpdatePasswordRequest updatePasswordRequest)
    {
        var response = await mediator.Send(new UpdateBossPharmacyPasswordCommand(id, updatePasswordRequest));
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<string>> Delete(long id)
    {
        var response = await mediator.Send(new DeleteBossPharmacyCommand(id));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<BossPharmacyResponse>> GetById(long id)
    {
        var response = await mediator.Send(new GetBossByIdCommand(id));
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<BossPharmacyResponse>>> GetBosses(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response = await mediator.Send(new GetBossesCommand(paginationRequest));
        return Ok(response);
    }
}