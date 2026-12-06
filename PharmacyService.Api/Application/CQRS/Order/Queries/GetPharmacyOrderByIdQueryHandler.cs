using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.CQRS.Order.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Order.Queries;

public record GetPharmacyOrderByIdQuery(
    long PharmacyId,
    long OrderId) : IRequest<OrderResponseForPharmacy>;

public class GetPharmacyOrderByIdQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetPharmacyOrderByIdQuery, OrderResponseForPharmacy>
{
    public async Task<OrderResponseForPharmacy> Handle(GetPharmacyOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders
            .Include(x => x.Deliver)
            .Include(x => x.OrderItems)
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.OrderId,
                cancellationToken);
        if (order == null)
        {
            throw new ResourceNotFoundException("Order not found");
        }

        if (order.Deliver != null)
        {
            var deliver = DeliverMappers.ToDeliverResponseForOrder(order.Deliver);
            return OrderMappers.ToOrderResponseForPharmacy(order, deliver);
        }

        return OrderMappers.ToOrderResponseForPharmacy(order);
    }
}