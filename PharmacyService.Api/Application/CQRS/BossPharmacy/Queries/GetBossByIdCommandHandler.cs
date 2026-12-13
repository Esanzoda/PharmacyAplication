using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.BossPharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Queries;

public record GetBossByIdCommand(
    long Id) : IRequest<BossPharmacyResponse>;

public class GetBossByIdCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetBossByIdCommand, BossPharmacyResponse>
{
    public async Task<BossPharmacyResponse> Handle(GetBossByIdCommand request, CancellationToken cancellationToken)
    {
        var boss = await dbContext.BossPharmacies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id,
                cancellationToken);

        if (boss is null)
        {
            throw new ResourceNotFoundException("Boss not found");
        }

        return BossPharmacyMapper.ToBossPharmacyResponse(boss);
    }
}