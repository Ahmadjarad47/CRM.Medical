namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record ProductCardDto(
    int Id,
    int CategoryId,
    string NameAr,
    string NameEn,
    string ImageUrl,
    string SaleUnit,
    decimal Price,
    decimal? DiscountPrice,
    decimal SavedAmount,
    string? TopBadge);
