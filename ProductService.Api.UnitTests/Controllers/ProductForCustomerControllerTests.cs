using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Controllers;
using ProductService.Api.Domain.Enums;

namespace ProductService.Api.UnitTests.Controllers;

public class ProductForCustomerControllerTests
{
    [Fact]
    public async Task GetAll_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetAll(request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetByName_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByName("TestProduct", request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetByCategoryId_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByCategoryId(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetPharmacyProductsByCategoryId_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetPharmacyProductsByCategoryId(1, 1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetBySalePrice_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetBySalePrice(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetByCountry_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();
        var country = new CountryEnum();

        var result = await controller.GetByCountry(country, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetById_Should_Return_Ok_And_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);

        var result = await controller.GetById(1);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<ProductForCustomerResponse>>(result);
    }

    [Fact]
    public async Task SearchByProductNameFromPharmacy_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.SearchByProductNameFromPharmacy(1, "TestName", request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }

    [Fact]
    public async Task GetByIdWithRecommendation_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new ProductForCustomerController(mockMediatr.Object);
        var request = new PaginationRequest();

        var result = await controller.GetByIdWithRecommendation(1, request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }
}