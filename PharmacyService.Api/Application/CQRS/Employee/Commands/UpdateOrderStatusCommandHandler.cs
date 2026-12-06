using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;
using PharmacyService.Contract.Events;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateOrderStatusCommand(
    long EmployeeId,
    long PharmacyId,
    long OrderId,
    OrderStatus NewOrderStatus) : IRequest<OrderStatus>;

public class UpdateOrderStatusCommandHandler(
    IApplicationDbContext dbContext,
    IPublishEndpoint publishEndpoint,
    ILogger<UpdateOrderStatusCommandHandler> logger) : IRequestHandler<UpdateOrderStatusCommand, OrderStatus>
{
    public async Task<OrderStatus> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.NewOrderStatus == OrderStatus.Shipped)
        {
            throw new BusinessException("Employee can't Shipped");
        }

        var order = await dbContext.Orders
            .Include(x => x.CustomerEntity)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId &&
                                      x.PharmacyId == request.PharmacyId,
                cancellationToken);

        if (order == null)
        {
            throw new ResourceNotFoundException("Order not found");
        }

        order.OrderStatus = request.NewOrderStatus;
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Employee {EmployeeId} changed order {OrderId} status from {OldStatus} to {NewStatus}",
            request.EmployeeId,
            request.OrderId,
            order.OrderStatus,
            request.NewOrderStatus);
        switch (request.NewOrderStatus)
        {
            case OrderStatus.Completed:
                await publishEndpoint.Publish(new OrderCompletedEvent
                {
                    Email = order.CustomerEntity.Email,
                    OrderId = order.Id,
                    TotalAmount = order.TotalAmount,
                    CompletedAt = order.UpdateAt,
                }, cancellationToken);
                break;
            case OrderStatus.Cancelled:
                await publishEndpoint.Publish(new OrderCancelledEvent()
                {
                    OrderId = order.Id,
                    Email = order.CustomerEntity.Email,
                    CustomerId = order.CustomerEntityId,
                    UpdateTime = order.UpdateAt
                }, cancellationToken);
                break;
        }

        return order.OrderStatus;
    }
}