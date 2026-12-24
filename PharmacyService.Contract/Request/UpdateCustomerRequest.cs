namespace PharmacyService.Contract.Request;

public record UpdateCustomerRequest
{
    public string? Name { get; init; }
    public string? Address { get; init; }
    public string? PhoneNumber { get; init; }
}