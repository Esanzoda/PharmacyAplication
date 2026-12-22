namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateEmployeeRequest
{
    public string? Name { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Address { get; init; }
}