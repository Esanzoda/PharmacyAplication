using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Order.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;

namespace PharmacyService.Api.Application.CQRS.Order.Queries;

public record GetPharmacyOrdersQuery(
    long PharmacyId,
    PaginationRequest PaginationRequest) : IRequest<List<OrderResponseForPharmacy>>;

public class GetPharmacyOrdersQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetPharmacyOrdersQuery, List<OrderResponseForPharmacy>>
{
    public async Task<List<OrderResponseForPharmacy>> Handle(GetPharmacyOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.OrderItems)
            .Where(x => x.PharmacyId == request.PharmacyId)
            .OrderByDescending(x => x.Id)
            .Skip((request.PaginationRequest.PageNumber - 1) * PaginationRequest.PageSize)
            .Take(PaginationRequest.PageSize)
            .ToListAsync(cancellationToken: cancellationToken);

        return OrderMappers.ToListOrderResponseForPharmacies(orders);
    }
}