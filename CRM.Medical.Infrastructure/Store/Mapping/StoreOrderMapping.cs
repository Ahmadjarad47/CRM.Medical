using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Store.Rules;

namespace CRM.Medical.Infrastructure.Store.Mapping;

internal static class StoreOrderMapping
{
    internal static CartItemDto MapCartItem(CartItem item)
    {
        var effective = ProductRules.EffectivePrice(item.Product);
        return new CartItemDto(
            item.Id,
            item.ProductId,
            item.Product.NameAr,
            item.Product.NameEn,
            item.Product.ImageUrl,
            item.Product.SaleUnit,
            item.Product.Price,
            item.Product.DiscountPrice,
            effective,
            item.Quantity,
            effective * item.Quantity);
    }

    internal static StoreOrderDto MapOrder(StoreOrder order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.Status,
            order.PaymentMethod,
            order.PaymentStatus,
            order.Subtotal,
            order.DiscountAmount,
            order.DeliveryFee,
            order.Total,
            order.CouponCodeSnapshot,
            order.DeliveryDurationSnapshot,
            order.OrderedAt);

    internal static StoreOrderDetailsDto MapOrderDetails(StoreOrder order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.LabClientId,
            order.Status,
            order.PaymentMethod,
            order.PaymentStatus,
            order.Subtotal,
            order.DiscountAmount,
            order.DeliveryFee,
            order.Total,
            order.CouponCodeSnapshot,
            order.DeliveryDurationSnapshot,
            order.Notes,
            order.OrderedAt,
            order.Items.Select(MapOrderItem).ToList());

    private static StoreOrderItemDto MapOrderItem(StoreOrderItem item) =>
        new(
            item.Id,
            item.ProductId,
            item.ProductNameSnapshot,
            item.SaleUnitSnapshot,
            item.ImageSnapshot,
            item.UnitPriceSnapshot,
            item.DiscountPriceSnapshot,
            item.Quantity,
            item.LineTotal);
}
