using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Entities;

namespace PharmacyService.Api.Application.CQRS.Order.Mapper;

public static class OrderMappers
{
    public static OrderEntity ToOrder(CreateOrderRequest request)
    {
        return new OrderEntity
        {
            OrderType = request.OrderType,
            PicKupTime = request.PicKupTime
        };
    }

    private static OrderItemResponse ToOrderItemResponse(OrderItemEntity orderItem)
    {
        return new OrderItemResponse
        {
            Id = orderItem.Id,
            ProductEntityId = orderItem.ProductEntityId,
            Quantity = orderItem.Quantity,
            Price = orderItem.Price,
            TotalPrice = orderItem.TotalPrice
        };
    }

    public static OrderResponseForCustomer ToOrderResponseForCustomer(OrderEntity order)
    {
        return new OrderResponseForCustomer
        {
            Id = order.Id,
            PharmacyId = order.PharmacyId,
            OrderType = order.OrderType,
            Address = order.Address,
            OrderStatus = order.OrderStatus,
            DeliveryFee = order.DeliveryFee,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            PicKupTime = order.PicKupTime,
            OrderItemResponses = order.OrderItems
                .Select(ToOrderItemResponse)
                .ToList()
        };
    }

    public static OrderResponseForCustomer ToOrderResponseForCustomer(OrderEntity order,
        DeliverResponseForOrder deliver)
    {
        return new OrderResponseForCustomer
        {
            Id = order.Id,
            PharmacyId = order.PharmacyId,
            OrderType = order.OrderType,
            Address = order.Address,
            Deliver = deliver,
            OrderStatus = order.OrderStatus,
            DeliveryFee = order.DeliveryFee,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            PicKupTime = order.PicKupTime,
            OrderItemResponses = order.OrderItems
                .Select(ToOrderItemResponse)
                .ToList()
        };
    }

    public static List<OrderResponseForCustomer> ToListOrderResponseForCustomers(List<OrderEntity> orders)
    {
        return orders
            .Select(ToOrderResponseForCustomer)
            .ToList();
    }

    public static OrderResponseForPharmacy ToOrderResponseForPharmacy(OrderEntity orderEntity,
        DeliverResponseForOrder deliver)
    {
        return new OrderResponseForPharmacy
        {
            Id = orderEntity.Id,
            CustomerId = orderEntity.CustomerEntityId,
            PharmacyId = orderEntity.PharmacyId,
            OrderType = orderEntity.OrderType,
            Address = orderEntity.Address,
            Deliver = deliver,
            OrderStatus = orderEntity.OrderStatus,
            PicKupTime = orderEntity.PicKupTime,
            DeliveryFee = orderEntity.DeliveryFee,
            TotalAmount = orderEntity.TotalAmount,
            CreatedAt = orderEntity.CreatedAt,
            OrderItemResponses = orderEntity.OrderItems
                .Select(ToOrderItemResponse)
                .ToList()
        };
    }

    public static OrderResponseForPharmacy ToOrderResponseForPharmacy(OrderEntity orderEntity)
    {
        return new OrderResponseForPharmacy
        {
            Id = orderEntity.Id,
            CustomerId = orderEntity.CustomerEntityId,
            PharmacyId = orderEntity.PharmacyId,
            OrderType = orderEntity.OrderType,
            Address = orderEntity.Address,
            OrderStatus = orderEntity.OrderStatus,
            PicKupTime = orderEntity.PicKupTime,
            DeliveryFee = orderEntity.DeliveryFee,
            TotalAmount = orderEntity.TotalAmount,
            CreatedAt = orderEntity.CreatedAt,
            OrderItemResponses = orderEntity.OrderItems
                .Select(ToOrderItemResponse)
                .ToList()
        };
    }

    public static List<OrderResponseForPharmacy> ToListOrderResponseForPharmacies(List<OrderEntity> orders)
    {
        return orders
            .Select(ToOrderResponseForPharmacy)
            .ToList();
    }
}