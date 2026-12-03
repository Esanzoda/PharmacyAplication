using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;

namespace PharmacyService.Api.Application.CQRS.Deliver.Queries;

public record GetAcceptedOrdersCommand(
    long DeliverId,
    PaginationRequest PaginationRequest) : IRequest<List<OrderResponseForDeliver>>;

public class GetAcceptedOrdersCommandHandler(
    IApplicationDbContext dbContext
) : IRequestHandler<GetAcceptedOrdersCommand, List<OrderResponseForDeliver>>
{
    public async Task<List<OrderResponseForDeliver>> Handle(GetAcceptedOrdersCommand request,
        CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Where(x => x.DeliverId == request.DeliverId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((request.PaginationRequest.PageNumber - 1) * PaginationRequest.PageSize)
            .Take(PaginationRequest.PageSize)
            .ToListAsync(cancellationToken);
        return DeliverMappers.ToListReserveOrdersForDeliver(orders);
    }
}