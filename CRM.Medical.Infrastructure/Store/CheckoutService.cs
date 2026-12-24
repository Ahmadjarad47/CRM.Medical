using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Rules;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class CheckoutService(
    MedicalDbContext db,
    IDateTimeProvider clock,
    CartLoader cartLoader,
    StoreSettingsProvider settingsProvider,
    IStoreOrderService orders) : ICheckoutService
{
    public async Task<StoreOrderDetailsDto> CheckoutAsync(
        string labClientId,
        PaymentMethod paymentMethod,
        string? notes,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var cart = await cartLoader.GetCartWithItemsAsync(labClientId, cancellationToken);
        if (cart.Items.Count == 0)
            throw new ApplicationBadRequestException("Cart is empty.");

        foreach (var item in cart.Items)
            ProductRules.EnsureProductCanBeSold(item.Product);

        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        if (paymentMethod == PaymentMethod.Online && !settings.OnlinePaymentEnabled)
            throw new ApplicationBadRequestException("Online payment is currently disabled.");
        if (paymentMethod == PaymentMethod.CashOnDelivery && !settings.CashOnDeliveryEnabled)
            throw new ApplicationBadRequestException("Cash on delivery is currently disabled.");

        var subtotal = cart.Items.Sum(i => ProductRules.EffectivePrice(i.Product) * i.Quantity);
        var discount = 0m;
        Coupon? coupon = null;
        if (cart.CouponId is not null)
        {
            coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Id == cart.CouponId.Value, cancellationToken)
                ?? throw new ApplicationBadRequestException("Coupon is no longer available.");
            CouponRules.EnsureCouponIsValid(coupon, clock.UtcNow);
            CouponRules.ValidateCouponForSubtotal(coupon, subtotal);
            discount = CouponRules.CalculateCouponDiscount(coupon, subtotal);
        }

        var order = new StoreOrder
        {
            OrderNumber = CreateOrderNumber(),
            LabClientId = labClientId,
            Status = StoreOrderStatus.Pending,
            PaymentMethod = paymentMethod,
            PaymentStatus = PaymentStatus.Pending,
            Subtotal = subtotal,
            DiscountAmount = discount,
            DeliveryFee = settings.DeliveryFee,
            Total = Math.Max(0, subtotal - discount + settings.DeliveryFee),
            CouponId = coupon?.Id,
            CouponCodeSnapshot = coupon?.Code,
            DeliveryDurationSnapshot = settings.DeliveryDurationText,
            Notes = notes?.Trim(),
            OrderedAt = clock.UtcNow
        };

        foreach (var item in cart.Items)
        {
            order.Items.Add(new StoreOrderItem
            {
                ProductId = item.ProductId,
                ProductNameSnapshot = item.Product.NameEn,
                SaleUnitSnapshot = item.Product.SaleUnit,
                ImageSnapshot = item.Product.ImageUrl,
                UnitPriceSnapshot = item.Product.Price,
                DiscountPriceSnapshot = item.Product.DiscountPrice,
                Quantity = item.Quantity,
                LineTotal = ProductRules.EffectivePrice(item.Product) * item.Quantity
            });
        }

        order.PaymentTransactions.Add(new PaymentTransaction
        {
            PaymentMethod = paymentMethod,
            Status = PaymentStatus.Pending,
            Amount = order.Total,
            Provider = paymentMethod == PaymentMethod.Online ? "ExternalGateway" : "CashOnDelivery",
            CreatedOnUtc = clock.UtcNow
        });

        db.StoreOrders.Add(order);
        db.CartItems.RemoveRange(cart.Items);
        cart.CouponId = null;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // The buyer reads their own order; GetOrderAsync needs the admin "store_orders" policy.
        return await orders.GetMyOrderAsync(labClientId, order.Id, cancellationToken);
    }

    private static string CreateOrderNumber() =>
        $"SO-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Random.Shared.Next(1000, 9999)}";
}
