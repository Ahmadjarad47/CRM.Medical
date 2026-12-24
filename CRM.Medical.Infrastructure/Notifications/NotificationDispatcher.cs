using System.Text.Json;
using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Notifications;

/// <summary>Stores the in-app notification, then pushes it to the users' devices.</summary>
internal sealed class NotificationDispatcher(
    MedicalDbContext db,
    IFirebasePushSender firebasePushSender,
    ILogger<NotificationDispatcher> logger)
{
    public async Task DeliverAsync(
        IReadOnlyCollection<string> userIds,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken)
    {
        var recipients = userIds
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (recipients.Length == 0)
            return;

        await PersistUserNotificationsAsync(recipients, title, body, data, cancellationToken);
        await SendPushToUserIdsAsync(recipients, title, body, data, cancellationToken);
    }

    private async Task PersistUserNotificationsAsync(
        IReadOnlyCollection<string> userIds,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken)
    {
        foreach (var userId in userIds)
        {
            db.UserNotifications.Add(new UserNotification
            {
                UserId = userId,
                Title = title,
                Body = body,
                Data = CreateDataDocument(data)
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SendPushToUserIdsAsync(
        IReadOnlyCollection<string> userIds,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken)
    {
        var tokens = await db.UserDeviceTokens
            .Where(x => userIds.Contains(x.UserId) && x.IsActive)
            .Select(x => x.FcmToken)
            .ToListAsync(cancellationToken);

        await SendToTokensAsync(tokens, title, body, data, cancellationToken);
    }

    private async Task SendToTokensAsync(
        IReadOnlyCollection<string> tokens,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken)
    {
        var normalizedTokens = tokens
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (normalizedTokens.Count == 0)
            return;

        var sendResults = await firebasePushSender.SendAsync(normalizedTokens, title, body, data, cancellationToken);
        var deactivatedTokens = sendResults
            .Where(x => x.ShouldDeactivateToken)
            .Select(x => x.Token)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (deactivatedTokens.Length > 0)
        {
            var staleTokens = await db.UserDeviceTokens
                .Where(x => deactivatedTokens.Contains(x.FcmToken))
                .ToListAsync(cancellationToken);

            foreach (var staleToken in staleTokens)
                staleToken.IsActive = false;

            await db.SaveChangesAsync(cancellationToken);
        }

        var failedCount = sendResults.Count(x => !x.IsSuccess);
        if (failedCount > 0)
        {
            logger.LogWarning(
                "Firebase push completed with failures. Failed={FailedCount}, Total={TotalCount}",
                failedCount,
                sendResults.Count);
        }
    }

    private static JsonDocument? CreateDataDocument(IReadOnlyDictionary<string, string>? data)
    {
        if (data is null || data.Count == 0)
            return null;

        return JsonDocument.Parse(JsonSerializer.Serialize(data));
    }
}
