namespace PharmacyService.Contract.Request;

public record UpdateEmployeeRequest
{
    public string? Name { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Address { get; init; }
}