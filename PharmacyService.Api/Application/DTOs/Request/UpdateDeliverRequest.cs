using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateDeliverRequest
{
    public required string Name { get; init; }
    public required string PhoneNumber { get; init; }
    public required string Email { get; init; }
    public required string Address { get; init; }
    public required VehicleType VehicleType { get; set; }
    public required string VehicleNumber { get; set; }
}