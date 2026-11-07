using System.Text.Json;
using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.User;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(MedicalDbContext db) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("packages")]
    public async Task<IActionResult> Packages(CancellationToken ct) =>
        Ok(await db.SubscriptionPackages.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Price).ToListAsync(ct));

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var now = DateTime.UtcNow;
        var rows = await db.UserSubscriptions.AsNoTracking().Include(x => x.SubscriptionPackage)
            .Where(x => x.UserId == userId).OrderByDescending(x => x.StartDate).ToListAsync(ct);
        return Ok(rows.Select(x => Map(x, now)));
    }

    [Authorize]
    [HttpPost("purchase")]
    public async Task<IActionResult> Purchase([FromBody] PurchaseSubscriptionRequest request, CancellationToken ct)
    {
        var package = await db.SubscriptionPackages.FirstOrDefaultAsync(x => x.Id == request.PackageId && x.IsActive, ct)
            ?? throw new ApplicationNotFoundException("Subscription package not found.");
        var userId = User.GetRequiredUserId();
        await db.UserSubscriptions.Where(x => x.UserId == userId && x.IsActive)
            .ExecuteUpdateAsync(x => x.SetProperty(s => s.IsActive, false), ct);
        var start = DateTime.UtcNow;
        var totalTests = CountIncludedTests(package.IncludedTests);
        var entity = new UserSubscription
        {
            UserId = userId,
            SubscriptionPackageId = package.Id,
            StartDate = start,
            EndDate = start.AddDays(package.ValidityDays),
            TotalTests = totalTests,
            RemainingTests = totalTests,
            NextProcedureDate = request.NextProcedureDate,
            IsActive = true
        };
        db.UserSubscriptions.Add(entity);
        await db.SaveChangesAsync(ct);
        entity.SubscriptionPackage = package;
        return Created($"/api/subscriptions/{entity.Id}", Map(entity, start));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("assign")]
    public async Task<IActionResult> Assign([FromBody] AssignSubscriptionRequest request, CancellationToken ct)
    {
        var package = await db.SubscriptionPackages.FirstOrDefaultAsync(x => x.Id == request.PackageId, ct)
            ?? throw new ApplicationNotFoundException("Subscription package not found.");
        var start = request.StartDate ?? DateTime.UtcNow;
        var totalTests = CountIncludedTests(package.IncludedTests);
        var entity = new UserSubscription
        {
            UserId = request.UserId,
            SubscriptionPackageId = package.Id,
            StartDate = start,
            EndDate = start.AddDays(package.ValidityDays),
            TotalTests = totalTests,
            RemainingTests = totalTests,
            NextProcedureDate = request.NextProcedureDate,
            IsActive = true
        };
        db.UserSubscriptions.Add(entity);
        await db.SaveChangesAsync(ct);
        entity.SubscriptionPackage = package;
        return Ok(Map(entity, DateTime.UtcNow));
    }

    private static int CountIncludedTests(JsonDocument? document)
    {
        if (document is null) return 0;
        return document.RootElement.ValueKind switch
        {
            JsonValueKind.Array => document.RootElement.GetArrayLength(),
            JsonValueKind.String => document.RootElement.GetString()?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length ?? 0,
            _ => 0
        };
    }

    private static object Map(UserSubscription x, DateTime now) => new
    {
        id = x.Id.ToString(),
        packageId = x.SubscriptionPackageId.ToString(),
        packageName = x.SubscriptionPackage.Name,
        userId = x.UserId,
        x.StartDate,
        x.EndDate,
        x.LastProcedureDate,
        x.NextProcedureDate,
        x.RemainingTests,
        x.TotalTests,
        status = x.IsActive && x.EndDate >= now ? "active" : "expired",
        isActive = x.IsActive && x.EndDate >= now
    };
}

public sealed record PurchaseSubscriptionRequest(int PackageId, DateTime? NextProcedureDate);
public sealed record AssignSubscriptionRequest(string UserId, int PackageId, DateTime? StartDate, DateTime? NextProcedureDate);
