using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Infrastructure.Store.Rules;

internal static class CouponRules
{
    internal static void EnsureCouponIsValid(Coupon coupon, DateTime now)
    {
        if (!coupon.IsActive)
            throw new ApplicationBadRequestException("Coupon is inactive.");
        if (coupon.StartsAt is not null && coupon.StartsAt > now)
            throw new ApplicationBadRequestException("Coupon is not active yet.");
        if (coupon.ExpiresAt is not null && coupon.ExpiresAt < now)
            throw new ApplicationBadRequestException("Coupon has expired.");
    }

    internal static void ValidateCouponForSubtotal(Coupon coupon, decimal subtotal)
    {
        if (coupon.MinimumSubtotal is not null && subtotal < coupon.MinimumSubtotal.Value)
            throw new ApplicationBadRequestException("Cart subtotal does not meet the coupon minimum.");
    }

    internal static decimal CalculateCouponDiscountIfValid(Coupon coupon, decimal subtotal, DateTime now)
    {
        var isUsable = coupon.IsActive
            && (coupon.StartsAt is null || coupon.StartsAt <= now)
            && (coupon.ExpiresAt is null || coupon.ExpiresAt >= now)
            && (coupon.MinimumSubtotal is null || subtotal >= coupon.MinimumSubtotal.Value);

        return isUsable ? CalculateCouponDiscount(coupon, subtotal) : 0m;
    }

    internal static decimal CalculateCouponDiscount(Coupon coupon, decimal subtotal)
    {
        var discount = coupon.DiscountType == DiscountType.Percentage
            ? subtotal * coupon.Amount / 100m
            : coupon.Amount;
        if (coupon.MaximumDiscountAmount is not null)
            discount = Math.Min(discount, coupon.MaximumDiscountAmount.Value);
        return Math.Min(discount, subtotal);
    }

    internal static string NormalizeCouponCode(string code) => code.Trim().ToUpperInvariant();

    internal static void ValidateCouponShape(
        DiscountType discountType,
        decimal amount,
        decimal? minimumSubtotal,
        decimal? maximumDiscountAmount,
        DateTime? startsAt,
        DateTime? expiresAt)
    {
        if (amount <= 0)
            throw new ApplicationBadRequestException("Coupon amount must be greater than zero.");
        if (discountType == DiscountType.Percentage && amount > 100)
            throw new ApplicationBadRequestException("Percentage coupon amount cannot exceed 100.");
        if (minimumSubtotal is < 0)
            throw new ApplicationBadRequestException("Minimum subtotal cannot be negative.");
        if (maximumDiscountAmount is < 0)
            throw new ApplicationBadRequestException("Maximum discount amount cannot be negative.");
        if (startsAt is not null && expiresAt is not null && startsAt > expiresAt)
            throw new ApplicationBadRequestException("Coupon start date must be before expiry date.");
    }
}
