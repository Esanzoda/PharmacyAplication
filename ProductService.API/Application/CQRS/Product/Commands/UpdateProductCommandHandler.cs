using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Api.Application.CQRS.Product.Mappers;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Application.Exception;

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

        var productExist = await dbContext.Products
            .AnyAsync(x => x.PharmacyId == request.PharmacyId &&
                           x.Id != request.Id &&
                           x.Name == request.Request.Name &&
                           x.ProductType == request.Request.ProductType,
                cancellationToken);
        if (productExist)
        {
            throw new ResourceIsAlreadyExistException(
                $"Product already exists with  information");
        }

        ProductMappers.ToProduct(product, request.Request);

        await dbContext.SaveChangesAsync(cancellationToken);

        return ProductMappers.ToProductForPharmacyResponse(product);
    }
}