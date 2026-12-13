using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Pharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Pharmacy.Commands;

public record UpdatePharmacyEmailCommand(
    long Id,
    string NewEmail) : IRequest<PharmacyResponse>;

public class UpdatePharmacyEmailCommandHandler(
    IApplicationDbContext dbContext) : IRequestHandler<UpdatePharmacyEmailCommand, PharmacyResponse>
{
    public async Task<PharmacyResponse> Handle(
        UpdatePharmacyEmailCommand request,
        CancellationToken cancellationToken)
    {
        var pharmacy = await dbContext.Pharmacies
            .FindAsync([request.Id],
                cancellationToken);

        if (pharmacy is null)
        {
            throw new ResourceNotFoundException("Pharmacy not found");
        }

        var pharmacyExist = await dbContext.Pharmacies
            .AnyAsync(x => x.Id != request.Id &&
                           x.Email == request.NewEmail.ToLower(),
                cancellationToken);

        if (pharmacyExist)
        {
            throw new ResourceIsAlreadyExistException("Pharmacy with this email already exist");
        }

        pharmacy.Email = request.NewEmail.ToLower();

        await dbContext.SaveChangesAsync(cancellationToken);

        return PharmacyMappers.ToPharmacyResponse(pharmacy);
    }
}