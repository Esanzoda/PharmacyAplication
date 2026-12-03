namespace PharmacyService.Api.Application.DTOs.Response;

public record DeliverResponseForOrder
{
    public required long Id { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
}