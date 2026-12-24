using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreBanner;

public sealed record SaveStoreBannerCommand(
    int? Id,
    string Title,
    IFormFile? Image,
    string? LinkUrl,
    string Location,
    int? CategoryId,
    int DisplayOrder,
    bool IsActive,
    DateTime? StartsAt,
    DateTime? EndsAt) : IRequest<StoreBannerDto>;
