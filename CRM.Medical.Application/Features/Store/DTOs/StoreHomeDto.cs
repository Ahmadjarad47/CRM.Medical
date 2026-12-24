namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreHomeDto(
    StoreSettingDto Settings,
    IReadOnlyList<ProductCategoryDto> Categories,
    IReadOnlyList<StoreBannerDto> Banners,
    IReadOnlyList<StoreSliderDto> Sliders);
