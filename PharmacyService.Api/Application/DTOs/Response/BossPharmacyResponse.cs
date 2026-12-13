using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.DTOs.Response;

public record BossPharmacyResponse
{
    public long Id { get; set; }
    public long PharmacyId { get; set; }
    public Role Role { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
}