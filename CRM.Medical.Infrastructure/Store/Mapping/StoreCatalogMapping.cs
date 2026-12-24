using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Domain.Entities.Store;

namespace CRM.Medical.Infrastructure.Store.Mapping;

internal static class StoreCatalogMapping
{
    internal static StoreSettingDto MapSetting(StoreSetting settings) =>
        new(
            settings.Id,
            settings.AnnouncementHeader,
            settings.ServiceTitle,
            settings.ServiceDescription,
            settings.DeliveryFee,
            settings.DeliveryDurationText,
            settings.CashOnDeliveryEnabled,
            settings.OnlinePaymentEnabled);

    internal static ProductCategoryDto MapCategory(ProductCategory category, IReadOnlyList<ProductCategoryDto>? subcategories = null) =>
        new(
            category.Id,
            category.NameAr,
            category.NameEn,
            category.Description,
            category.ImageUrl,
            category.ParentCategoryId,
            category.DisplayOrder,
            category.IsActive,
            subcategories ?? []);

    internal static ProductCardDto MapProductCard(Product product)
    {
        var saved = product.DiscountPrice is not null ? Math.Max(0, product.Price - product.DiscountPrice.Value) : 0m;
        return new ProductCardDto(
            product.Id,
            product.CategoryId,
            product.NameAr,
            product.NameEn,
            product.ImageUrl,
            product.SaleUnit,
            product.Price,
            product.DiscountPrice,
            saved,
            product.TopBadge);
    }

    internal static ProductDetailsDto MapProductDetails(Product product)
    {
        var saved = product.DiscountPrice is not null ? Math.Max(0, product.Price - product.DiscountPrice.Value) : 0m;
        return new ProductDetailsDto(
            product.Id,
            product.CategoryId,
            product.Category.NameAr,
            product.Category.NameEn,
            product.NameAr,
            product.NameEn,
            product.Description,
            product.ImageUrl,
            product.SaleUnit,
            product.Price,
            product.DiscountPrice,
            saved,
            product.TopBadge,
            product.IsRecommended,
            product.IsBestSeller,
            product.IsActive);
    }

    internal static StoreBannerDto MapBanner(StoreBanner banner) =>
        new(
            banner.Id,
            banner.Title,
            banner.ImageUrl,
            banner.LinkUrl,
            banner.Location,
            banner.CategoryId,
            banner.DisplayOrder);

    internal static StoreSliderDto MapSlider(StoreSlider slider) =>
        new(
            slider.Id,
            slider.Title,
            slider.Type,
            slider.DisplayOrder,
            slider.Products
                .Where(sp => sp.Product.IsActive && (sp.Product.Category is null || sp.Product.Category.IsActive))
                .OrderBy(sp => sp.DisplayOrder)
                .Select(sp => MapProductCard(sp.Product))
                .ToList());

    internal static CouponDto MapCoupon(Coupon coupon) =>
        new(
            coupon.Id,
            coupon.Code,
            coupon.DiscountType,
            coupon.Amount,
            coupon.MinimumSubtotal,
            coupon.MaximumDiscountAmount,
            coupon.StartsAt,
            coupon.ExpiresAt,
            coupon.IsActive);
}
