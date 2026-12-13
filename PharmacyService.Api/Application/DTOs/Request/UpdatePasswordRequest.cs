namespace PharmacyService.Api.Application.DTOs.Request;

public record UpdatePasswordRequest
{
    public required string OldPassword { get; init; }
    public required string NewPassword { get; init; }
}