using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.DTOs.Response;

public record DeliverResponse
{
    public long Id { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public required string PhoneNumber { get; init; }
    public required string Email { get; init; }
    public decimal Shot { get; init; }
    public required VehicleType VehicleType { get; set; }
    public required string VehicleNumber { get; set; }
}