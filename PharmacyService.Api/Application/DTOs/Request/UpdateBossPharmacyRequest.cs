namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateBossPharmacyRequest
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}