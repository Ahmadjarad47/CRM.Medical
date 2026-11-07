using System.Text.Json;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.API.Contracts.Admin.SubscriptionPackages;

public sealed record CreateSubscriptionPackageRequest(
    string Name,
    decimal Price,
    int ValidityDays,
    JsonElement? IncludedTests,
    SubscriptionPackageTargetAudience TargetAudience,
    string? ImageUrl,
    string? BackgroundColor,
    string? TextColor,
    bool IsActive = true);
