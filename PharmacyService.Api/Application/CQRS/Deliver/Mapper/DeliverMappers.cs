using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Entities;
using Role = PharmacyService.Api.Domain.Enums.Role;

namespace PharmacyService.Api.Application.CQRS.Deliver.Mapper;

public static class DeliverMappers
{
    public static DeliverEntity ToDeliver(DeliverRequest request)
    {
        return new DeliverEntity
        {
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email.ToLower(),
            Address = request.Address,
            Role = Role.Deliver,
            Shot = 0,
            VehicleNumber = request.VehicleNumber,
            VehicleType = request.VehicleType
        };
    }

    public static void ToDeliver(DeliverEntity deliver, UpdateDeliverRequest request)
    {
        deliver.Name = request.Name;
        deliver.PhoneNumber = request.PhoneNumber;
        deliver.Email = request.Email.ToLower();
        deliver.Address = request.Address;
        deliver.VehicleNumber = request.VehicleNumber;
        deliver.VehicleType = request.VehicleType;
    }

    public static DeliverResponse ToDeliverResponse(DeliverEntity deliver)
    {
        return new DeliverResponse
        {
            Id = deliver.Id,
            Name = deliver.Name,
            Address = deliver.Address,
            PhoneNumber = deliver.PhoneNumber,
            Email = deliver.Email,
            Shot = deliver.Shot,
            VehicleType = deliver.VehicleType,
            VehicleNumber = deliver.VehicleNumber
        };
    }

    public static List<DeliverResponse> ToListDeliverResponse(List<DeliverEntity> delivers)
    {
        return delivers
            .Select(ToDeliverResponse)
            .ToList();
    }


    public static OrderResponseForDeliver ToReserveOrderForDeliver(OrderEntity order)
    {
        return new OrderResponseForDeliver
        {
            Id = order.Id,
            CustomerId = order.CustomerEntityId,
            PharmacyId = order.PharmacyId,
            OrderType = order.OrderType,
            Address = order.Address,
            OrderStatus = order.OrderStatus,
            DeliveryFee = order.DeliveryFee,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
        };
    }

    public static List<OrderResponseForDeliver> ToListReserveOrdersForDeliver(List<OrderEntity> orders)
    {
        return orders
            .Select(ToReserveOrderForDeliver)
            .ToList();
    }

    public static DeliverResponseForOrder ToDeliverResponseForOrder(DeliverEntity deliverEntity)
    {
        return new DeliverResponseForOrder()
        {
            Name = deliverEntity.Name,
            PhoneNumber = deliverEntity.PhoneNumber,
            VehicleType = deliverEntity.VehicleType,
            VehicleNumber = deliverEntity.VehicleNumber
        };
    }
}