namespace PharmacyService.Api.Domain.Enums;

public enum OrderStatus
{
    Pending,
    ReadyForPickup,
    Shipped,
    Completed,
    Cancelled
}