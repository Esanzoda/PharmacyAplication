namespace PharmacyService.Api.Application.DTOs.Request;

public record BossPharmacyRequest
{
    public long PharmacyId { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
};