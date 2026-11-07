using System.Text.Json;
using CRM.Medical.Application.Features.SubscriptionPackages.DTOs;
using CRM.Medical.Domain.Entities;
using MediatR;

namespace CRM.Medical.Application.Features.SubscriptionPackages.Commands.UpdateSubscriptionPackage;

public sealed record UpdateSubscriptionPackageCommand(
    int Id,
    string Name,
    decimal Price,
    int ValidityDays,
    JsonElement? IncludedTests,
    SubscriptionPackageTargetAudience TargetAudience,
    string? ImageUrl,
    string? BackgroundColor,
    string? TextColor,
    bool IsActive) : IRequest<SubscriptionPackageDto>;
