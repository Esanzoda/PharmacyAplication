using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;
using PharmacyService.Contract.Events;

namespace PharmacyService.Api.Application.CQRS.Deliver.Commands;

public record UpdateOrderStatusCommand(
    long DeliverId,
    long OrderId,
    DeliverUpdateOrderStatus NewOrderStatus) : IRequest<OrderStatus>;

public class UpdateOrderStatusCommandHandler(
    IApplicationDbContext dbContext,
    IPublishEndpoint publishEndpoint) : IRequestHandler<UpdateOrderStatusCommand, OrderStatus>
{
    public async Task<OrderStatus> Handle(
        UpdateOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var deliver = await dbContext.Delivers
            .FindAsync([request.DeliverId],
                cancellationToken);

        if (deliver is null)
        {
            throw new ResourceNotFoundException("Deliver not found");
        }

        var dbQuery = dbContext.Orders;
        var isNewOrderStatusCanceled = request.NewOrderStatus == DeliverUpdateOrderStatus.Canceled;
        if (isNewOrderStatusCanceled)
        {
            dbQuery.Include(x => x.Deliver);
        }

        var order = await dbQuery
            .FirstOrDefaultAsync(x => x.Id == request.OrderId &&
                                      x.DeliverId == request.DeliverId,
                cancellationToken);

        if (order is null)
        {
            throw new ResourceNotFoundException("Order not found");
        }

        if (isNewOrderStatusCanceled)
        {
            order.Deliver = null;
        }

        order.OrderStatus = (OrderStatus)request.NewOrderStatus;
        await dbContext.SaveChangesAsync(cancellationToken);

        if (order.OrderStatus == OrderStatus.Completed)
        {
            await publishEndpoint.Publish(new OrderCompletedEvent
            {
                Email = order.CustomerEntity.Email,
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                CompletedAt = order.UpdateAt,
            }, cancellationToken);
        }
        else if (order.OrderStatus == OrderStatus.Shipped)
        {
            await publishEndpoint.Publish(new OrderIsShippingEvent()
            {
                Email = order.CustomerEntity.Email,
                OrderId = order.Id,
                CustomerId = order.CustomerEntityId,
                TotalAmount = order.TotalAmount,
                DeliveryFee = order.DeliveryFee,
                ShippedAt = order.UpdateAt,
                DeliverName = deliver.Name
            }, cancellationToken);
        }

        return order.OrderStatus;
    }
}