namespace ProductService.Api.Application.DTOs.Response;

public class ProductBatchForCustomerResponse
{
    public int Quantity { get; init; }
    public DateOnly ProductionDate { get; init; }
    public DateOnly ExpiryDate { get; init; }
}