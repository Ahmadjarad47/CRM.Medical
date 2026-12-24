namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record CategoryPageDto(
    ProductCategoryDto Category,
    IReadOnlyList<ProductCategoryDto> Subcategories,
    IReadOnlyList<ProductCardDto> Products,
    IReadOnlyList<StoreBannerDto> Banners,
    IReadOnlyList<StoreSliderDto> Sliders);
