using ProductService.Api.Domain.Enums;

namespace ProductService.Api.Application.DTOs.Request;

public class UpdateProductRequest
{
    public string? Name { get; init; }
    public ProductType? ProductType { get; init; }
    public CountryEnum? Country { get; init; }
    public long? CategoryId { get; init; }
    public string? Description { get; init; }
    public string? Barcode { get; init; }
    public decimal? SalePrice { get; init; }
}