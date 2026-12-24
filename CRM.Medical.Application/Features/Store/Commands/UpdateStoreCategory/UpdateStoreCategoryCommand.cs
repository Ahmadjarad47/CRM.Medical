using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Store.Commands.UpdateStoreCategory;

public sealed record UpdateStoreCategoryCommand(int Id, string NameAr, string NameEn, string? Description, IFormFile? Image, int? ParentCategoryId, int DisplayOrder, bool IsActive) : IRequest<ProductCategoryDto>;
