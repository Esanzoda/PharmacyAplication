namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateDeliverRequest
{
    public string? Name { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Address { get; init; }
    public string? VehicleNumber { get; set; }
}