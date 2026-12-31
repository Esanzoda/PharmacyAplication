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
public class PharmacyController(IPharmacyEndpoint pharmacyEndpoint) : ControllerBase
{
    [HttpPatch]
    public async Task<ActionResult<PharmacyResponse>> UpdateName(
        [FromQuery] UpdatePharmacyRequest updatePharmacyRequest)
    {
        var id = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await pharmacyEndpoint.Update(id, updatePharmacyRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<PharmacyResponse>> GetInformation()
    {
        var id = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await pharmacyEndpoint.GetInformation(id);
        return Ok(response);
    }
}