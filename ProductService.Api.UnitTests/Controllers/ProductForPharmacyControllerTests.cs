using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Controllers;
using ProductService.Api.Domain.Enums;

namespace ProductService.Api.UnitTests.Controllers;

public class ProductForPharmacyControllerTests
{
    [Fact]
    public async Task Add_Should_Return_Ok_And_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var newProduct = new ProductRequest
        {
            Name = "Test",
            Barcode = "Test"
        };
        var result = await controller.Add(1, newProduct);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<ProductForPharmacyResponse>>(result);
    }

    [Fact]
    public async Task Update_Should_Return_Ok_And_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var updateProduct = new UpdateProductRequest
        {
            Name = "Test",
        };
        var result = await controller.Update(1, 1, updateProduct);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<ProductForPharmacyResponse>>(result);
    }

    [Fact]
    public async Task DeleteById_Should_Return_Ok_And_string()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);

        var result = await controller.DeleteById(1, 1);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<string>>(result);
    }

    [Fact]
    public async Task GetById_Should_Return_Ok_And_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);

        var result = await controller.GetById(1, 1);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<ProductForPharmacyResponse>>(result);
    }

    [Fact]
    public async Task GetAll_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetAll(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetByBarcode_Should_Return_Ok_And_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);

        var result = await controller.GetByBarcode(1, "Test");

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<ProductForPharmacyResponse>>(result);
    }

    [Fact]
    public async Task GetByName_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByName(1, "Test", request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetByCategory_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByCategory(1, 1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetOutOfStock_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetOutOfStock(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetLowOfStock_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetLowOfStock(1, 1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetByPurchasePrice_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByPurchasePrice(1, 1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetByOrderPrice_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByPurchasePrice(1, 1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetByCountry_Should_Return_Ok_And_List_ProductForPharmacyResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();
        var country = new CountryEnum();

        var result = await controller.GetByCountry(1, country, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForPharmacyResponse>>>(result);
    }

    [Fact]
    public async Task GetExpiredProducts_Should_Return_Ok_And_List_ExpiredResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForPharmacyController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetExpiredProducts(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ExpiredResponse>>>(result);
    }
}