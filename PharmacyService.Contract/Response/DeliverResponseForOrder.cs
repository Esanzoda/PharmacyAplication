using PharmacyService.Contract.Enums;

namespace PharmacyService.Contract.Response;

public record DeliverResponseForOrder
{
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public required VehicleType VehicleType { get; set; }
    public required string VehicleNumber { get; set; }
}