using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using CRM.Medical.Infrastructure.Store.Rules;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class CartService(
    MedicalDbContext db,
    IDateTimeProvider clock,
    CartLoader cartLoader,
    StoreSettingsProvider settingsProvider) : ICartService
{
    public async Task<CartDto> GetAsync(string labClientId, CancellationToken cancellationToken)
    {
        var cart = await cartLoader.GetOrCreateCartAsync(labClientId, cancellationToken);
        return await BuildCartDtoAsync(cart, cancellationToken);
    }

    public async Task<CartDto> AddItemAsync(
        string labClientId,
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        if (quantity <= 0)
            throw new ApplicationBadRequestException("Quantity must be greater than zero.");

        var product = await db.Products.Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store product '{productId}' was not found.");

        ProductRules.EnsureProductCanBeSold(product);

        var cart = await cartLoader.GetOrCreateCartAsync(labClientId, cancellationToken);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
        {
            cart.Items.Add(new CartItem { ProductId = productId, Product = product, Quantity = quantity });
        }
        else
        {
            item.Quantity += quantity;
        }

        await db.SaveChangesAsync(cancellationToken);
        return await BuildCartDtoAsync(cart, cancellationToken);
    }

    public async Task<CartDto> UpdateItemAsync(
        string labClientId,
        int cartItemId,
        int quantity,
        CancellationToken cancellationToken)
    {
        if (quantity <= 0)
            throw new ApplicationBadRequestException("Quantity must be greater than zero.");

        var cart = await cartLoader.GetCartWithItemsAsync(labClientId, cancellationToken);
        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId)
            ?? throw new ApplicationNotFoundException($"Cart item '{cartItemId}' was not found.");

        ProductRules.EnsureProductCanBeSold(item.Product);
        item.Quantity = quantity;

        await db.SaveChangesAsync(cancellationToken);
        return await BuildCartDtoAsync(cart, cancellationToken);
    }

    public async Task RemoveItemAsync(string labClientId, int cartItemId, CancellationToken cancellationToken)
    {
        var cart = await cartLoader.GetCartWithItemsAsync(labClientId, cancellationToken);
        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId)
            ?? throw new ApplicationNotFoundException($"Cart item '{cartItemId}' was not found.");

        db.CartItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<CartDto> ApplyCouponAsync(string labClientId, string code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ApplicationBadRequestException("Coupon code is required.");

        var cart = await cartLoader.GetCartWithItemsAsync(labClientId, cancellationToken);
        if (cart.Items.Count == 0)
            throw new ApplicationBadRequestException("Cart is empty.");

        var coupon = await GetValidCouponAsync(code, cancellationToken);
        var subtotal = cart.Items.Sum(i => ProductRules.EffectivePrice(i.Product) * i.Quantity);
        CouponRules.ValidateCouponForSubtotal(coupon, subtotal);

        cart.CouponId = coupon.Id;
        await db.SaveChangesAsync(cancellationToken);
        return await BuildCartDtoAsync(cart, cancellationToken);
    }

    public async Task<CartDto> RemoveCouponAsync(string labClientId, CancellationToken cancellationToken)
    {
        var cart = await cartLoader.GetOrCreateCartAsync(labClientId, cancellationToken);
        cart.CouponId = null;
        await db.SaveChangesAsync(cancellationToken);
        return await BuildCartDtoAsync(cart, cancellationToken);
    }

    private async Task<CartDto> BuildCartDtoAsync(Cart cart, CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        await db.Entry(cart).Collection(c => c.Items).Query()
            .Include(i => i.Product)
            .ThenInclude(p => p.Category)
            .LoadAsync(cancellationToken);
        if (cart.CouponId is not null)
            await db.Entry(cart).Reference(c => c.Coupon).LoadAsync(cancellationToken);

        var items = cart.Items.OrderBy(i => i.Id).Select(StoreOrderMapping.MapCartItem).ToList();
        var subtotal = items.Sum(i => i.LineTotal);
        var discount = cart.Coupon is null ? 0m : CouponRules.CalculateCouponDiscountIfValid(cart.Coupon, subtotal, clock.UtcNow);
        var deliveryFee = items.Count == 0 ? 0m : settings.DeliveryFee;
        return new CartDto(
            cart.Id,
            items,
            cart.Coupon?.Code,
            subtotal,
            discount,
            deliveryFee,
            Math.Max(0, subtotal - discount + deliveryFee),
            settings.DeliveryDurationText);
    }

    private async Task<Coupon> GetValidCouponAsync(string code, CancellationToken cancellationToken)
    {
        var normalizedCode = CouponRules.NormalizeCouponCode(code);
        var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code == normalizedCode, cancellationToken)
            ?? throw new ApplicationNotFoundException("Coupon was not found.");
        CouponRules.EnsureCouponIsValid(coupon, clock.UtcNow);
        return coupon;
    }
}
