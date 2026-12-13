using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Commands;

public record UpdateBossPharmacyCommand(
    long Id,
    UpdateBossPharmacyRequest Request) : IRequest<BossPharmacyResponse>;

public class UpdateBossPharmacyCommandHandler(
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService) : IRequestHandler<UpdateBossPharmacyCommand, BossPharmacyResponse>
{
    public async Task<BossPharmacyResponse> Handle(UpdateBossPharmacyCommand request,
        CancellationToken cancellationToken)
    {
        var boss = await dbContext.BossPharmacies
            .FirstOrDefaultAsync(x => x.Id == request.Id,
                cancellationToken);

        if (boss is null)
        {
            throw new ResourceNotFoundException("Boss not found");
        }

        if (request.Request.Email != null)
        {
            var emailExist = await dbContext.BossPharmacies
                .AnyAsync(x => x.Id != request.Id &&
                               x.Email == request.Request.Email,
                    cancellationToken);
            if (emailExist)
            {
                throw new ResourceIsAlreadyExistException("Boss with this email exist");
            }

            boss.Email = request.Request.Email;
        }

        if (request.Request.PhoneNumber != null)
        {
            var numberExist = await dbContext.BossPharmacies
                .AnyAsync(x => x.Id != request.Id &&
                               x.PhoneNumber == request.Request.PhoneNumber,
                    cancellationToken);
            if (numberExist)
            {
                throw new ResourceIsAlreadyExistException("Boss with this number exist");
            }

            boss.PhoneNumber = request.Request.PhoneNumber;
        }

        if (request.Request.Address != null)
        {
            await geocodingService.GetCoordinatesAsync(request.Request.Address);
            boss.Address = request.Request.Address;
        }

        if (request.Request.Name != null)
        {
            boss.Name = request.Request.Name;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return BossPharmacyMapper.ToBossPharmacyResponse(boss);
    }
}