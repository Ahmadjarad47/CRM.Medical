using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Notifications;

/// <summary>Turns an admin's target (one user, one role or everyone) into active user ids.</summary>
internal sealed class NotificationAudienceResolver(MedicalDbContext db)
{
    public async Task<IReadOnlyCollection<string>> ResolveAsync(
        string? userId,
        string? role,
        CancellationToken cancellationToken)
    {
        var targetUserId = InputGuard.TrimToNull(userId);
        var targetRole = NormalizeAdminNotificationRole(role);
        if (targetUserId is not null && targetRole is not null)
            throw new ApplicationBadRequestException("TargetUserId and TargetRole cannot be used together.");

        var users = db.Users.Where(x => x.IsActive);
        if (targetUserId is not null)
        {
            users = users.Where(x => x.Id == targetUserId);
        }
        else if (targetRole is not null)
        {
            var normalizedRoleName = targetRole.ToUpperInvariant();
            var roleUserIds =
                from userRole in db.UserRoles
                join dbRole in db.Roles on userRole.RoleId equals dbRole.Id
                where dbRole.NormalizedName == normalizedRoleName
                select userRole.UserId;
            users = users.Where(x => roleUserIds.Contains(x.Id));
        }

        return await users.Select(x => x.Id).ToListAsync(cancellationToken);
    }

    private static string? NormalizeAdminNotificationRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return null;

        var normalizedRole = role.Trim();
        return normalizedRole switch
        {
            var value when value.Equals(UserRoles.Doctor, StringComparison.OrdinalIgnoreCase) => UserRoles.Doctor,
            var value when value.Equals(UserRoles.LabPartner, StringComparison.OrdinalIgnoreCase) => UserRoles.LabPartner,
            var value when value.Equals(UserRoles.Patient, StringComparison.OrdinalIgnoreCase) => UserRoles.Patient,
            _ => throw new ApplicationBadRequestException(
                "TargetRole must be one of: Doctor, LabPartner, Patient, or omitted for all users.")
        };
    }
}
