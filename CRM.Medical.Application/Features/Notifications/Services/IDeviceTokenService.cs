namespace CRM.Medical.Application.Features.Notifications.Services;

public interface IDeviceTokenService
{
    Task SaveDeviceTokenAsync(
        string userId,
        NotificationDeviceTokenUpsertRequest request,
        CancellationToken cancellationToken);

    Task RemoveDeviceTokenAsync(
        string userId,
        string fcmToken,
        CancellationToken cancellationToken);
}
