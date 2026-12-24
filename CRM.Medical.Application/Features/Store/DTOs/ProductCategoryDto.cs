namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record ProductCategoryDto(
    int Id,
    string NameAr,
    string NameEn,
    string? Description,
    string? ImageUrl,
    int? ParentCategoryId,
    int DisplayOrder,
    bool IsActive,
    IReadOnlyList<ProductCategoryDto> Subcategories);
