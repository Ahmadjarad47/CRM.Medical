using System.Text.Json;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Notifications.DTOs;
using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Notifications;

internal sealed class NotificationService(
    MedicalDbContext db,
    NotificationAudienceResolver audience,
    NotificationDispatcher dispatcher,
    ILogger<NotificationService> logger) : INotificationService
{
    public async Task<PagedResult<UserNotificationDto>> GetUserNotificationsAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalizedUserId = userId.Trim();

        return await db.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == normalizedUserId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToPagedResultAsync(page, pageSize, MapNotificationDto, cancellationToken);
    }

    public async Task SendAdminNotificationAsync(
        AdminNotificationRequest request,
        CancellationToken cancellationToken)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var body = request.Body?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
            throw new ApplicationBadRequestException("Title is required.");

        if (string.IsNullOrWhiteSpace(body))
            throw new ApplicationBadRequestException("Body is required.");

        var userIds = await audience.ResolveAsync(request.TargetUserId, request.TargetRole, cancellationToken);
        await dispatcher.DeliverAsync(userIds, title, body, request.Data, cancellationToken);
    }

    public Task SendToUserAsync(
        string userId,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken) =>
        SendToUsersAsync([userId], title, body, data, cancellationToken);

    public async Task SendToUsersAsync(
        IReadOnlyCollection<string> userIds,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.DeliverAsync(userIds, title, body, data, cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "Push notification delivery failed. Workflow will continue.");
        }
    }

    public Task SendWorkflowNotificationAsync(
        WorkflowNotificationRequest request,
        CancellationToken cancellationToken)
    {
        var template = NotificationTemplates.Build(request);
        return SendToUsersAsync(request.UserIds, template.Title, template.Body, request.Data, cancellationToken);
    }

    private static UserNotificationDto MapNotificationDto(UserNotification notification) =>
        new(
            notification.Id,
            notification.Title,
            notification.Body,
            ToStringDictionary(notification.Data),
            notification.IsRead,
            notification.CreatedAt,
            notification.ReadAt);

    private static IReadOnlyDictionary<string, string>? ToStringDictionary(JsonDocument? document)
    {
        if (document is null)
            return null;

        return JsonSerializer.Deserialize<Dictionary<string, string>>(document.RootElement.GetRawText());
    }
}
