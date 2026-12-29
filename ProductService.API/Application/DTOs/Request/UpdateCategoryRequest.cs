namespace ProductService.Api.Application.DTOs.Request;

public record UpdateCategoryRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
}