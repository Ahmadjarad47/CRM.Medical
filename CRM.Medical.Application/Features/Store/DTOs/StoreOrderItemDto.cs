namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreOrderItemDto(
    int Id,
    int ProductId,
    string ProductNameSnapshot,
    string SaleUnitSnapshot,
    string ImageSnapshot,
    decimal UnitPriceSnapshot,
    decimal? DiscountPriceSnapshot,
    int Quantity,
    decimal LineTotal);
