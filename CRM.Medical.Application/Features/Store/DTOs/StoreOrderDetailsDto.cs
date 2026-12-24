using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreOrderDetailsDto(
    int Id,
    string OrderNumber,
    string LabClientId,
    StoreOrderStatus Status,
    PaymentMethod PaymentMethod,
    PaymentStatus PaymentStatus,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal Total,
    string? CouponCodeSnapshot,
    string DeliveryDurationSnapshot,
    string? Notes,
    DateTime OrderedAt,
    IReadOnlyList<StoreOrderItemDto> Items);
