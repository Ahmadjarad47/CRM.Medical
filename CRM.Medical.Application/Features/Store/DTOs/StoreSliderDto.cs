using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreSliderDto(
    int Id,
    string Title,
    StoreSliderType Type,
    int DisplayOrder,
    IReadOnlyList<ProductCardDto> Products);
