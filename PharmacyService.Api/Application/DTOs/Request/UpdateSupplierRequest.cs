namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateSupplierRequest
{
    public string? Name { get; init; }
    public string? PhoneNumber { get; init; }
    public string? VehicleNumber { get; init; }
    public string? Address { get; init; }
}