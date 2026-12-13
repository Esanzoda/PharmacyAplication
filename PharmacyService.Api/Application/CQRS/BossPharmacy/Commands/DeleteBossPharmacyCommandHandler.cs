using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.Common;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Commands;

public record DeleteBossPharmacyCommand(
    long Id) : IRequest<string>;

public class DeleteBossPharmacyCommandHandler(
    IApplicationDbContext dbContext) : IRequestHandler<DeleteBossPharmacyCommand, string>
{
    public async Task<string> Handle(DeleteBossPharmacyCommand request, CancellationToken cancellationToken)
    {
        var boss = await dbContext.BossPharmacies
            .FirstOrDefaultAsync(x => x.Id == request.Id,
                cancellationToken);

        if (boss is null)
        {
            throw new ResourceNotFoundException("Boss not found");
        }

        dbContext.BossPharmacies
            .Remove(boss);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Message.Deleted;
    }
}