using ProductService.Api.Domain.Enums;

namespace ProductService.Api.Application.DTOs.Request;

public class UpdateProductRequest
{
    public required string Name { get; init; }
    public ProductType ProductType { get; init; }
    public CountryEnum Country { get; set; }
    public long CategoryId { get; init; }
    public string Description { get; init; } = string.Empty;
}