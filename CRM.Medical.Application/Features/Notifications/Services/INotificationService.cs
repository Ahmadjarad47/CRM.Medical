using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Notifications.DTOs;

namespace CRM.Medical.Application.Features.Notifications.Services;

public interface INotificationService
{
    Task<PagedResult<UserNotificationDto>> GetUserNotificationsAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task SendAdminNotificationAsync(
        AdminNotificationRequest request,
        CancellationToken cancellationToken);

    Task SendToUserAsync(
        string userId,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken);

    Task SendToUsersAsync(
        IReadOnlyCollection<string> userIds,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data,
        CancellationToken cancellationToken);

    Task SendWorkflowNotificationAsync(
        WorkflowNotificationRequest request,
        CancellationToken cancellationToken);
}
