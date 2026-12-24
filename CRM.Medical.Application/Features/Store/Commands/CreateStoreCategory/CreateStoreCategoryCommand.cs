using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Store.Commands.CreateStoreCategory;

public sealed record CreateStoreCategoryCommand(string NameAr, string NameEn, string? Description, IFormFile? Image, int? ParentCategoryId, int DisplayOrder, bool IsActive) : IRequest<ProductCategoryDto>;
