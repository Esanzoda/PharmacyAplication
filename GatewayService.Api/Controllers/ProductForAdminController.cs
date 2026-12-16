using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.Contract.Enums;
using ProductService.ApiClient.Clients.IProductApi;
using ProductService.Contract.Request;
using ProductService.Contract.Response;
using CountryEnum = ProductService.Contract.Enums.CountryEnum;

namespace GatewayService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Roles = nameof(Position.AdminPharmacy) + nameof(Position.ManagerPharmacy) +
                   nameof(Role.BossPharmacy))]
public class ProductForAdminController(IProductForPharmacy productForAdminEndpoint) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ProductForPharmacyResponse>> Add(
        [FromBody] ProductRequest request)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await productForAdminEndpoint.Add(pharmacyId, request);
        return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<ProductForPharmacyResponse>> Update(
        long id,
        [FromBody] UpdateProductRequest request)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await productForAdminEndpoint.Update(pharmacyId, id, request);
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<string>> DeleteById(long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await productForAdminEndpoint.DeleteById(id, pharmacyId);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<ProductForPharmacyResponse>> GetById(
        long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await productForAdminEndpoint.GetById(id, pharmacyId);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetAll(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetAll(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<ProductForPharmacyResponse>> GetByBarcode(
        string barcode)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await productForAdminEndpoint.GetByBarcode(pharmacyId, barcode);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetByName(
        string name,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetByName(pharmacyId, name, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetByCategory(
        long categoryId,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetByCategory(pharmacyId, categoryId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetOutOfStockAsync(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetOutOfStock(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetLowOfStockAsync(
        int minimumQuantity,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetLowOfStock(pharmacyId, minimumQuantity, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetByPurchasePriceAsync(
        decimal price,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetByPurchasePrice(pharmacyId, price, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetByOrderPrice(
        decimal price,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response =
            await productForAdminEndpoint.GetByOrderPrice(pharmacyId, price, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductForPharmacyResponse>>> GetByCountry(
        CountryEnum country,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response =
            await productForAdminEndpoint.GetByCountry(pharmacyId, country, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpiredResponse>>> GetExpiredProducts(
        [FromQuery] PaginationRequest paginationRequest
    )
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);

        var response = await productForAdminEndpoint.GetExpiredProducts(pharmacyId,
            paginationRequest);
        return Ok(response);
    }
}