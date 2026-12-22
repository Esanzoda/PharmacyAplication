namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdateEmailRequest
{
    public required long Id { get; init; }
    public required string Email { get; init; }
}