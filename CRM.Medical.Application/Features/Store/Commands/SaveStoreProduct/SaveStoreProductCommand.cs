using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreProduct;

public sealed record SaveStoreProductCommand(
    int? Id,
    int CategoryId,
    string NameAr,
    string NameEn,
    string? Description,
    IFormFile? Image,
    string SaleUnit,
    decimal Price,
    decimal? DiscountPrice,
    string? TopBadge,
    int DisplayOrder,
    bool IsRecommended,
    bool IsBestSeller,
    bool IsActive) : IRequest<ProductDetailsDto>;
