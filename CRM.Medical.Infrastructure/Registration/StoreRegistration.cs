using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Infrastructure.Store;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Online store: catalog, cart, checkout, orders and administration.</summary>
internal static class StoreRegistration
{
    public static IServiceCollection AddStore(this IServiceCollection services)
    {
        services.AddScoped<StoreCategoryTree>();
        services.AddScoped<StoreSettingsProvider>();
        services.AddScoped<CartLoader>();
        services.AddScoped<IStoreHomeService, StoreHomeService>();
        services.AddScoped<IProductCatalogService, ProductCatalogService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<IStoreOrderService, StoreOrderService>();
        services.AddScoped<IStoreSettingsService, StoreSettingsService>();
        services.AddScoped<IStoreCategoryAdminService, StoreCategoryAdminService>();
        services.AddScoped<IStoreProductAdminService, StoreProductAdminService>();
        services.AddScoped<IStoreSliderService, StoreSliderService>();
        services.AddScoped<IStoreBannerService, StoreBannerService>();
        services.AddScoped<IStoreCouponService, StoreCouponService>();

        return services;
    }
}
