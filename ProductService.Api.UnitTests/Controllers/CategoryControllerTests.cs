using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Controllers;
using ProductService.Api.Domain.Enums;

namespace ProductService.Api.UnitTests.Controllers;

public class CategoryControllerTests
{
    [Fact]
    public async Task Add_Should_Return_Ok_And_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();

        var controller = new CategoryController(mockMediatr.Object);
        var request = new CreateCategoryRequest
        {
            Name = "Tets",
            Description = "Test"
        };

        var result = await controller.Add(request);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<CategoryResponse>>(result);
    }

    [Fact]
    public async Task Update_Should_Return_Ok_And_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);
        var updateCategoryRequest = new UpdateCategoryRequest
        {
            Name = "Test"
        };

        var result = await controller.Update(1, updateCategoryRequest);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<CategoryResponse>>(result);
    }

    [Fact]
    public async Task GetById_Should_Return_Ok_And_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<CategoryResponse>>(result);
    }
    
    [Fact]
    public async Task GetAll_Should_Return_Ok_And_List_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);
        var page = new PaginationRequest();

        var result = await controller.GetAll(page);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<CategoryResponse>>>(result);
    }

    [Fact]
    public async Task DeleteById_Should_Return_Ok_And_string()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);

        var result = await controller.DeleteById(1);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<string>>(result);
    }


    [Fact]
    public async Task GetProducts_Should_Return_Ok_And_List_ProductForCustomerResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);
        var page = new PaginationRequest();

        var result = await controller.GetProducts(1, page);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<ProductForCustomerResponse>>>(result);
    }


    [Fact]
    public async Task GetByName_Should_Return_Ok_And_List_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);

        var result = await controller.GetByName("Test");

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<CategoryResponse>>>(result);
    }


    [Fact]
    public async Task GetByStatus_Should_Return_Ok_And_List_CategoryResponse()
    {
        var mockMediatr = new Mock<IMediator>();
        var controller = new CategoryController(mockMediatr.Object);
        var status = new CategoryStatus();
        var page = new PaginationRequest();

        var result = await controller.GetByStatus(status, page);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<ActionResult<List<CategoryResponse>>>(result);
    }
}