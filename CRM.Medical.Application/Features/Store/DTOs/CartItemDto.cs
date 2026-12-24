namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record CartItemDto(
    int Id,
    int ProductId,
    string ProductNameAr,
    string ProductNameEn,
    string ImageUrl,
    string SaleUnit,
    decimal UnitPrice,
    decimal? DiscountPrice,
    decimal EffectiveUnitPrice,
    int Quantity,
    decimal LineTotal);
