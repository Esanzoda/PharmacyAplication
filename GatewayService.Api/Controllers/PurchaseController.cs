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
[Authorize(Roles = $"{nameof(Position.ManagerPharmacy)},{nameof(Role.BossPharmacy)}")]
public class PurchaseController(IPurchaseEndpoint purchaseEndpoint) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PurchaseResponse>> Add(
        [FromBody] PurchaseRequest request)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await purchaseEndpoint.Add(employeeId, request, pharmacyId);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<PurchaseResponse>> GetById(long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response = await purchaseEndpoint.GetById(pharmacyId, id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseResponse>>> GetAll(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response = await purchaseEndpoint.GetAll(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseResponse>>> GetPurchasesBySupplierIdForSpecificDate(
        long supplierId,
        [FromQuery] DateOnly dateOnly,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await purchaseEndpoint.GetPurchasesBySupplierIdForSpecificDate(
                supplierId, pharmacyId, dateOnly, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseItemResponse>>> GetPurchaseItemByPurchaseId(
        long purchaseId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await purchaseEndpoint.GetPurchaseItemByPurchaseId(
                purchaseId, pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseResponse>>> GetPurchasesByDate(
        [FromQuery] DateOnly dateOnly,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await purchaseEndpoint.GetPurchasesByDate(
                pharmacyId, dateOnly, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseResponse>>> GetPurchasesBySupplierId(
        long supplierId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await purchaseEndpoint.GetPurchasesBySupplierId(supplierId, pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseResponse>>> GetPurchaseByEmployeeId(
        long employeeId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await purchaseEndpoint.GetPurchaseByEmployeeId(
                pharmacyId, employeeId, paginationRequest);
        return Ok(response);
    }


    [HttpDelete]
    public async Task<ActionResult<string>> DeleteById(long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await purchaseEndpoint.DeleteById(employeeId, id, pharmacyId);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseResponse>> AddItem(long purchaseId,
        PurchaseItemRequest purchaseItemRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response = await purchaseEndpoint.AddItem(pharmacyId, purchaseId, purchaseItemRequest);
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<PurchaseResponse>> RemoveItem(long purchaseId,
        long purchaseItemId)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var employeeId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response =
            await purchaseEndpoint.RemoveItem(employeeId, purchaseId, pharmacyId, purchaseItemId);
        return Ok(response);
    }
}