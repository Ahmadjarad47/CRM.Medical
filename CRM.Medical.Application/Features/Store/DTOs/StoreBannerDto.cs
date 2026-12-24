namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreBannerDto(
    int Id,
    string Title,
    string ImageUrl,
    string? LinkUrl,
    string Location,
    int? CategoryId,
    int DisplayOrder);
