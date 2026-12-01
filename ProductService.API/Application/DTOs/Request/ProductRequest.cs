using ProductService.Api.Domain.Enums;

namespace ProductService.Api.Application.DTOs.Request;

public record ProductRequest
{
    public required string Name { get; init; }
    public ProductType ProductType { get; init; }
    public CountryEnum Country { get; set; }
    public long CategoryId { get; init; }
    public string Description { get; init; } = string.Empty;
    public decimal SalePrice { get; init; }
    public required string Barcode { get; init; }
}