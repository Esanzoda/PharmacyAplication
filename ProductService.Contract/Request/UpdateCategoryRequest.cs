namespace ProductService.Contract.Request;

public record UpdateCategoryRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
}