using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreOrderDto(
    int Id,
    string OrderNumber,
    StoreOrderStatus Status,
    PaymentMethod PaymentMethod,
    PaymentStatus PaymentStatus,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal Total,
    string? CouponCodeSnapshot,
    string DeliveryDurationSnapshot,
    DateTime OrderedAt);
