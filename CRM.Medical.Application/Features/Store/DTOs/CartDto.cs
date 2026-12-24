namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record CartDto(
    int Id,
    IReadOnlyList<CartItemDto> Items,
    string? CouponCode,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal Total,
    string DeliveryDurationText);
