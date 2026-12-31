using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Pharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Pharmacy.Queries;

public record GetPharmacyByIdQuery(
    long Id) : IRequest<PharmacyResponse>;

public class GetPharmacyByIdQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetPharmacyByIdQuery, PharmacyResponse>
{
    public async Task<PharmacyResponse> Handle(GetPharmacyByIdQuery request, CancellationToken cancellationToken)
    {
        var pharmacy = await dbContext.Pharmacies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id,
                    cancellationToken)
            ;
        if (pharmacy is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        return PharmacyMappers.ToPharmacyResponse(pharmacy);
    }
}