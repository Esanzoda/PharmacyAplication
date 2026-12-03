using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.Deliver.Commands;

public record AcceptOrderCommand(
    long OrderId,
    long DeliverId) : IRequest<OrderResponseForDeliver>;

public class AcceptOrderCommandHandler(
    IApplicationDbContext dbContext) : IRequestHandler<AcceptOrderCommand, OrderResponseForDeliver>
{
    public async Task<OrderResponseForDeliver> Handle(
        AcceptOrderCommand request,
        CancellationToken cancellationToken)
    {
        var deliver = await dbContext.Delivers
            .FindAsync([request.DeliverId],
                cancellationToken);
        if (deliver == null)
        {
            throw new ResourceNotFoundException("Deliver not found");
        }

        var order = await dbContext.Orders
            .FirstOrDefaultAsync(x => x.Id == request.OrderId &&
                                      x.OrderStatus == OrderStatus.ReadyForPickup &&
                                      x.Deliver == null,
                cancellationToken);
        if (order is null)
        {
            throw new ResourceNotFoundException("Order already has reserved ");
        }

        order.Deliver = deliver;
        await dbContext.SaveChangesAsync(cancellationToken);

        return DeliverMappers.ToReserveOrderForDeliver(order);
    }
}