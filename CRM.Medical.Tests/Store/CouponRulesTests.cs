using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Store.Rules;

namespace CRM.Medical.Tests.Store;

public sealed class CouponRulesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);

    private static Coupon TenPercent() => new()
    {
        Code = "TEN",
        DiscountType = DiscountType.Percentage,
        Amount = 10,
        IsActive = true,
        StartsAt = Now.AddDays(-1),
        ExpiresAt = Now.AddDays(1)
    };

    [Fact]
    public void Running_coupon_discounts_the_cart() =>
        Assert.Equal(20m, CouponRules.CalculateCouponDiscountIfValid(TenPercent(), 200m, Now));

    [Fact]
    public void Expired_coupon_gives_no_discount()
    {
        var coupon = TenPercent();
        coupon.ExpiresAt = Now.AddMinutes(-1);
        Assert.Equal(0m, CouponRules.CalculateCouponDiscountIfValid(coupon, 200m, Now));
    }

    [Fact]
    public void Coupon_that_has_not_started_gives_no_discount()
    {
        var coupon = TenPercent();
        coupon.StartsAt = Now.AddMinutes(1);
        Assert.Equal(0m, CouponRules.CalculateCouponDiscountIfValid(coupon, 200m, Now));
    }

    [Fact]
    public void Fixed_discount_never_exceeds_the_subtotal()
    {
        var coupon = TenPercent();
        coupon.DiscountType = DiscountType.FixedAmount;
        coupon.Amount = 500;
        Assert.Equal(200m, CouponRules.CalculateCouponDiscountIfValid(coupon, 200m, Now));
    }
}
