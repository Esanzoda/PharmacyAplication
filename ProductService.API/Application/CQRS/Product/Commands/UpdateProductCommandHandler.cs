using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Api.Application.CQRS.Product.Mappers;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Application.Exception;
using ProductService.Api.Domain.Enums;

namespace ProductService.Api.Application.CQRS.Product.Commands;

public record UpdateProductCommand(
    long PharmacyId,
    long Id,
    UpdateProductRequest Request) : IRequest<ProductForPharmacyResponse>;

public class UpdateProductCommandHandler(IProductDbContext dbContext) :
    IRequestHandler<UpdateProductCommand, ProductForPharmacyResponse>
{
    public async Task<ProductForPharmacyResponse> Handle(UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.Id,
                cancellationToken);

        if (product == null)
        {
            throw new ResourceNotFoundException($"Product with this id {request.Id} not found");
        }

        if (request.Request.Name != null)
        {
            product.Name = request.Request.Name;
        }

        if (request.Request.Barcode != null)
        {
            product.Barcode = request.Request.Barcode;
        }

        if (request.Request.Description != null)
        {
            product.Description = request.Request.Description;
        }

        if (request.Request.Country != null)
        {
            product.Country = (CountryEnum)request.Request.Country;
        }

        if (request.Request.ProductType != null)
        {
            product.ProductType = (ProductType)request.Request.ProductType;
        }

        if (request.Request.SalePrice != null)
        {
            product.SalePrice = (decimal)request.Request.SalePrice;
        }

        if (request.Request.CategoryId != null)
        {
            var category = await dbContext.Categories
                .FirstOrDefaultAsync(x => x.Id == request.Request.CategoryId,
                    cancellationToken);

            if (category is null)
            {
                throw new ResourceNotFoundException("Category not found");
            }

            product.CategoryEntity = category;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return ProductMappers.ToProductForPharmacyResponse(product);
    }
}