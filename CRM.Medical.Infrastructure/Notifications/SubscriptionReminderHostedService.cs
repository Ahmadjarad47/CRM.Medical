using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Notifications;

internal sealed class SubscriptionReminderHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<SubscriptionReminderHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendSubscriptionRemindersAsync(stoppingToken);
                await SendSpecialTaskRemindersAsync(stoppingToken);
                await SendOfferRemindersAsync(stoppingToken);
            }
            catch (Exception ex) { logger.LogError(ex, "Subscription reminder scan failed."); }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task SendSubscriptionRemindersAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var now = DateTime.UtcNow;
        var until = now.AddDays(3);
        var today = DateOnly.FromDateTime(now.AddHours(3));
        var rows = await db.UserSubscriptions
            .Where(x => x.IsActive && x.LastReminderDate != today && x.NextProcedureDate != null && x.NextProcedureDate >= now && x.NextProcedureDate <= until)
            .ToListAsync(ct);
        foreach (var row in rows)
        {
            await notifications.SendToUserAsync(
                row.UserId,
                "موعد التحليل القادم",
                $"موعد الإجراء القادم بتاريخ {row.NextProcedureDate:yyyy-MM-dd}.",
                new Dictionary<string, string> { ["url"] = "/patient/test-requests", ["subscriptionId"] = row.Id.ToString() },
                ct);
            row.LastReminderDate = today;
        }
        if (rows.Count > 0) await db.SaveChangesAsync(ct);
    }

    private async Task SendSpecialTaskRemindersAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var localNow = DateTime.UtcNow.AddHours(3);
        var today = DateOnly.FromDateTime(localNow);
        var nextHour = TimeOnly.FromDateTime(localNow.AddHours(1));
        var rows = await db.SpecialAccountTasks
            .Where(x => x.ReminderEnabled && !x.ReminderSent && !x.Completed && x.DueDate == today)
            .ToListAsync(ct);
        rows = rows.Where(x => x.DueTime is null || x.DueTime <= nextHour).ToList();
        foreach (var row in rows)
        {
            await notifications.SendToUserAsync(
                row.UserId,
                "تذكير بمهمة يومية",
                row.Title,
                new Dictionary<string, string> { ["url"] = "/special/daily-tasks", ["taskId"] = $"task-{row.Id}" },
                ct);
            row.ReminderSent = true;
        }
        if (rows.Count > 0) await db.SaveChangesAsync(ct);
    }

    private async Task SendOfferRemindersAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var now = DateTime.UtcNow;
        var until = now.AddDays(3);
        var offers = await db.SlideCards
            .Where(x => x.IsActive && x.ReminderSentAt == null && x.ExpiryDate >= now && x.ExpiryDate <= until)
            .ToListAsync(ct);
        if (offers.Count == 0) return;

        var patientIds = await (
            from userRole in db.UserRoles
            join role in db.Roles on userRole.RoleId equals role.Id
            where role.Name == "Patient"
            select userRole.UserId)
            .Distinct()
            .ToListAsync(ct);

        foreach (var offer in offers)
        {
            if (patientIds.Count > 0)
            {
                await notifications.SendToUsersAsync(
                    patientIds,
                    "عرض ينتهي قريباً",
                    $"عرض {offer.Title} ينتهي بتاريخ {offer.ExpiryDate:yyyy-MM-dd}.",
                    new Dictionary<string, string>
                    {
                        ["url"] = string.IsNullOrWhiteSpace(offer.DetailPageLink) ? "/offers" : offer.DetailPageLink,
                        ["offerId"] = offer.Id.ToString()
                    },
                    ct);
            }
            offer.ReminderSentAt = now;
        }
        await db.SaveChangesAsync(ct);
    }
}
