using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Notifications;

/// <summary>Remembers which devices receive a user's push messages.</summary>
internal sealed class DeviceTokenService(MedicalDbContext db) : IDeviceTokenService
{
    public async Task SaveDeviceTokenAsync(
        string userId,
        NotificationDeviceTokenUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedToken = request.FcmToken.Trim();
        var normalizedDeviceType = request.DeviceType.Trim();
        if (string.IsNullOrWhiteSpace(normalizedToken))
            throw new ApplicationBadRequestException("FcmToken is required.");

        var deviceType = NormalizeDeviceType(normalizedDeviceType)
            ?? throw new ApplicationBadRequestException("DeviceType must be one of: Web, Android, iOS.");

        var existing = await db.UserDeviceTokens
            .FirstOrDefaultAsync(x => x.FcmToken == normalizedToken, cancellationToken);

        if (existing is null)
        {
            db.UserDeviceTokens.Add(new UserDeviceToken
            {
                UserId = userId,
                FcmToken = normalizedToken,
                DeviceType = deviceType,
                IsActive = true
            });
        }
        else
        {
            existing.UserId = userId;
            existing.DeviceType = deviceType;
            existing.IsActive = true;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveDeviceTokenAsync(string userId, string fcmToken, CancellationToken cancellationToken)
    {
        var normalizedToken = fcmToken.Trim();
        if (string.IsNullOrWhiteSpace(normalizedToken))
            return;

        var tokenRows = await db.UserDeviceTokens
            .Where(x => x.UserId == userId && x.FcmToken == normalizedToken)
            .ToListAsync(cancellationToken);

        if (tokenRows.Count == 0)
            return;

        foreach (var row in tokenRows)
            row.IsActive = false;

        await db.SaveChangesAsync(cancellationToken);
    }

    private static string? NormalizeDeviceType(string deviceType) =>
        deviceType switch
        {
            var value when value.Equals("Web", StringComparison.OrdinalIgnoreCase) => "Web",
            var value when value.Equals("Android", StringComparison.OrdinalIgnoreCase) => "Android",
            var value when value.Equals("iOS", StringComparison.OrdinalIgnoreCase) => "iOS",
            _ => null
        };
}
