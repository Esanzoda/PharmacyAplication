using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Queries;

public record GetBossesCommand(
    PaginationRequest PaginationRequest) : IRequest<List<BossPharmacyResponse>>;

public class GetBossesCommandHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetBossesCommand, List<BossPharmacyResponse>>
{
    public async Task<List<BossPharmacyResponse>> Handle(GetBossesCommand request, CancellationToken cancellationToken)
    {
        var bosses = await dbContext.BossPharmacies
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((request.PaginationRequest.PageNumber - 1) * PaginationRequest.PageSize)
            .Take(PaginationRequest.PageSize)
            .ToListAsync(cancellationToken);

        return BossPharmacyMapper.ToListBossPharmacyResponse(bosses);
    }
}