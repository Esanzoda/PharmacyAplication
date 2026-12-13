using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;
using PharmacyService.Api.Services.Password;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Commands;

public record CreateBossPharmacyCommand(
    BossPharmacyRequest BossPharmacyRequest
) : IRequest<BossPharmacyResponse>;

public class CreateBossPharmacyCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordService passwordService,
    IGeocodingService geocodingService) : IRequestHandler<CreateBossPharmacyCommand, BossPharmacyResponse>
{
    public async Task<BossPharmacyResponse> Handle(CreateBossPharmacyCommand request,
        CancellationToken cancellationToken)
    {
        var bossExist = await dbContext.BossPharmacies
            .AnyAsync(x => x.Email == request.BossPharmacyRequest.Email.ToLower() ||
                           x.PhoneNumber == request.BossPharmacyRequest.PhoneNumber,
                cancellationToken);
        
        if (bossExist)
        {
            throw new ResourceIsAlreadyExistException("This Email or Phone number already exist");
        }

        var pharmacy = await dbContext.Pharmacies
            .AnyAsync(x => x.Id == request.BossPharmacyRequest.PharmacyId,
                cancellationToken);

        if (!pharmacy)
        {
            throw new ResourceNotFoundException("Pharmacy not found");
        }

        await geocodingService.GetCoordinatesAsync(request.BossPharmacyRequest.Address);
        var newBoss = BossPharmacyMapper.ToBossPharmacy(request.BossPharmacyRequest);
        newBoss.PasswordHash = await passwordService.PasswordHash(request.BossPharmacyRequest.Password);

        await dbContext.BossPharmacies.AddAsync(newBoss, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BossPharmacyMapper.ToBossPharmacyResponse(newBoss);
    }
}