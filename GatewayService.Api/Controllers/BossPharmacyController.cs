using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.ApiClient.Clients.IPharmacyApi;
using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;

namespace GatewayService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class BossPharmacyController(IBossPharmacy bossPharmacy) : ControllerBase
{
    [Authorize(Roles = nameof(Role.Admin))]
    [HttpPost]
    public async Task<ActionResult<BossPharmacyResponse>> Add(BossPharmacyRequest bossPharmacyRequest)
    {
        var response = await bossPharmacy.Add(bossPharmacyRequest);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.BossPharmacy))]
    [HttpPatch]
    public async Task<ActionResult<BossPharmacyResponse>> Update(long id,
        [FromQuery] UpdateBossPharmacyRequest bossPharmacyRequest)
    {
        var response = await bossPharmacy.Update(id, bossPharmacyRequest);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.BossPharmacy))]
    [HttpPatch]
    public async Task<ActionResult<string>> UpdatePassword(long id,
        [FromQuery] UpdatePasswordRequest updatePasswordRequest)
    {
        var response = await bossPharmacy.UpdatePassword(id, updatePasswordRequest);
        return Ok(response);
    }


    [Authorize(Roles = nameof(Role.Admin))]
    [HttpDelete]
    public async Task<ActionResult<string>> Delete(long id)
    {
        var response = await bossPharmacy.Delete(id);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Admin))]
    [HttpGet]
    public async Task<ActionResult<BossPharmacyResponse>> GetById(long id)
    {
        var response = await bossPharmacy.GetById(id);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Role.Admin))]
    [HttpGet]
    public async Task<ActionResult<List<BossPharmacyResponse>>> GetBosses(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var response = await bossPharmacy.GetBosses(paginationRequest);
        return Ok(response);
    }
}