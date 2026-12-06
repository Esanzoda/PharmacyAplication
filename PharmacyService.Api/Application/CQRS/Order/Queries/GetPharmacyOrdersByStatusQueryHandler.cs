using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Order.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.Order.Queries;

public record GetPharmacyOrdersByStatusQuery(
    long PharmacyId,
    OrderStatus OrderStatus,
    PaginationRequest PaginationRequest) : IRequest<List<OrderResponseForPharmacy>>;

public class GetPharmacyOrdersByStatusQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetPharmacyOrdersByStatusQuery, List<OrderResponseForPharmacy>>
{
    public async Task<List<OrderResponseForPharmacy>> Handle(GetPharmacyOrdersByStatusQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.OrderItems)
            .Where(x => x.PharmacyId == request.PharmacyId &&
                        x.OrderStatus == request.OrderStatus)
            .OrderByDescending(x => x.Id)
            .Skip((request.PaginationRequest.PageNumber - 1) * PaginationRequest.PageSize)
            .Take(PaginationRequest.PageSize)
            .ToListAsync(cancellationToken);
        return OrderMappers.ToListOrderResponseForPharmacies(orders);
    }
}