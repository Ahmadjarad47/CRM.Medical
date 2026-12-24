namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record ProductDetailsDto(
    int Id,
    int CategoryId,
    string CategoryNameAr,
    string CategoryNameEn,
    string NameAr,
    string NameEn,
    string? Description,
    string ImageUrl,
    string SaleUnit,
    decimal Price,
    decimal? DiscountPrice,
    decimal SavedAmount,
    string? TopBadge,
    bool IsRecommended,
    bool IsBestSeller,
    bool IsActive);
