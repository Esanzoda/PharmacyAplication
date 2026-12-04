using PharmacyService.Contract.Enums;

namespace PharmacyService.Contract.Request;

public record DeliverRequest
{
    public required string Name { get; init; }
    public required string PhoneNumber { get; init; }
    public required string Email { get; init; }
    public required string Address { get; init; }
    public required string Password { get; init; }
    public required VehicleType VehicleType { get; set; }
    public required string VehicleNumber { get; set; }
}