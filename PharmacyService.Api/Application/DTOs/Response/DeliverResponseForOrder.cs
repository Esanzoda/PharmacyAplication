using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.DTOs.Response;

public record DeliverResponseForOrder
{
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public required VehicleType VehicleType { get; set; }
    public required string VehicleNumber { get; set; }
}