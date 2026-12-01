using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Domain.Entities;
using ProductService.Contract.Grpc;

namespace ProductService.Api.Application.CQRS.Product.Mappers;

public static class ProductMappers
{
    public static ProductEntity ToProduct(ProductRequest request)
    {
        return new ProductEntity
        {
            Name = request.Name,
            ProductType = request.ProductType,
            CategoryEntityId = request.CategoryId,
            Description = request.Description,
            SalePrice = request.SalePrice,
            Barcode = request.Barcode,
            Country = request.Country
        };
    }

    public static void ToProduct(ProductEntity product, UpdateProductRequest request)
    {
        product.Name = request.Name;
        product.ProductType = request.ProductType;
        product.CategoryEntityId = request.CategoryId;
        product.Description = request.Description;
        product.Country = request.Country;
    }

    private static ProductBatchResponse ToProductBatchForPharmacyResponse(ProductBatch productBatch)
    {
        return new ProductBatchResponse
        {
            Id = productBatch.Id,
            Quantity = productBatch.Quantity,
            ProductionDate = productBatch.ProductionDate,
            ExpiryDate = productBatch.ExpiryDate,
            PurchasePrice = productBatch.PurchasePrice
        };
    }

    public static ProductForPharmacyResponse ToProductForPharmacyResponse(ProductEntity product)
    {
        return new ProductForPharmacyResponse
        {
            Id = product.Id,
            PharmacyId = product.PharmacyId,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryEntityId,
            Stock = product.Stock,
            SalePrice = product.SalePrice,
            Barcode = product.Barcode,
            ProductType = product.ProductType,
            Country = product.Country,
            ProductBatchResponses = product.ProductBatches
                .Select(ToProductBatchForPharmacyResponse)
                .ToList()
        };
    }

    public static List<ProductForPharmacyResponse> ToListProductForPharmacyResponse(List<ProductEntity> products)
    {
        return products
            .Select(ToProductForPharmacyResponse)
            .ToList();
    }

    private static ProductBatchForCustomerResponse ToProductBatchForCustomerResponse(ProductBatch productBatch)
    {
        return new ProductBatchForCustomerResponse
        {
            Quantity = productBatch.Quantity,
            ProductionDate = productBatch.ProductionDate,
            ExpiryDate = productBatch.ExpiryDate
        };
    }

    public static ProductForCustomerResponse ToProductForCustomerResponse(ProductEntity productEntity)
    {
        return new ProductForCustomerResponse
        {
            Id = productEntity.Id,
            PharmacyId = productEntity.PharmacyId,
            Name = productEntity.Name,
            Description = productEntity.Description,
            CategoryEntityId = productEntity.CategoryEntityId,
            Stock = productEntity.Stock,
            SalePrice = productEntity.SalePrice,
            ProductType = productEntity.ProductType,
            Barcode = productEntity.Barcode,
            Country = productEntity.Country,
            ProductBatchForCustomerResponses = productEntity.ProductBatches
                .Select(ToProductBatchForCustomerResponse)
                .ToList()
        };
    }

    public static List<ProductForCustomerResponse> ToListProductForCustomerResponse(List<ProductEntity> products)
    {
        return products
            .Select(ToProductForCustomerResponse)
            .ToList();
    }

    public static ProductGrpcResponse ToProductGrpcResponse(ProductEntity productEntity)
    {
        return new ProductGrpcResponse
        {
            ProductId = productEntity.Id,
            PharmacyId = productEntity.PharmacyId,
            Stock = productEntity.Stock,
            SalePrice = (double)productEntity.SalePrice,
        };
    }

    public static ProductsGrpcResponseFromProductService ToProductsGrpcResponseFromProductService(
        List<ProductEntity> products)
    {
        var response = new ProductsGrpcResponseFromProductService();

        response.Products.AddRange(
            products.Select(ToProductGrpcResponse));

        return response;
    }
}