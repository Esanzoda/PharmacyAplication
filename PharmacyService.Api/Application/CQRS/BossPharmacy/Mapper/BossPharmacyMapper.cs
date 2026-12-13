using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Mapper;

public static class BossPharmacyMapper
{
    public static Domain.Entities.BossPharmacy ToBossPharmacy(BossPharmacyRequest request)
    {
        return new Domain.Entities.BossPharmacy
        {
            PharmacyId = request.PharmacyId,
            Role = Role.BossPharmacy,
            Name = request.Name,
            Address = request.Address,
            Email = request.Email.ToLower(),
            PhoneNumber = request.PhoneNumber
        };
    }

    public static BossPharmacyResponse ToBossPharmacyResponse(Domain.Entities.BossPharmacy bossPharmacy)
    {
        return new BossPharmacyResponse
        {
            Id = bossPharmacy.Id,
            PharmacyId = bossPharmacy.PharmacyId,
            Role = bossPharmacy.Role,
            Name = bossPharmacy.Name,
            Address = bossPharmacy.Address,
            Email = bossPharmacy.Email,
            PhoneNumber = bossPharmacy.PhoneNumber,
        };
    }

    public static List<BossPharmacyResponse> ToListBossPharmacyResponse(
        List<Domain.Entities.BossPharmacy> bossPharmacies)
    {
        return bossPharmacies
            .Select(ToBossPharmacyResponse)
            .ToList();
    }
}