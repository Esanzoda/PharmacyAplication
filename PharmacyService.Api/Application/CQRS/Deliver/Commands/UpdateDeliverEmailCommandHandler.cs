using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Deliver.Commands;

public record UpdateDeliverEmailCommand(long Id,
    UpdateEmailRequest UpdateEmailRequest) : IRequest<DeliverResponse>;

public class UpdateDeliverEmailCommandHandler(
    IApplicationDbContext dbContext
) : IRequestHandler<UpdateDeliverEmailCommand, DeliverResponse>
{
    public async Task<DeliverResponse> Handle(UpdateDeliverEmailCommand request, CancellationToken cancellationToken)
    {
        var deliver = await dbContext.Delivers
            .FindAsync([request.Id],
                cancellationToken);

        if (deliver is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        var exist = await dbContext.Delivers
            .AnyAsync(x => x.Id != request.Id &&
                           x.Email == request.UpdateEmailRequest.Email,
                cancellationToken);

        if (exist)
        {
            throw new ResourceIsAlreadyExistException("This email already exist");
        }

        deliver.Email = request.UpdateEmailRequest.Email;

        await dbContext.SaveChangesAsync(cancellationToken);

        return DeliverMappers.ToDeliverResponse(deliver);
    }
}