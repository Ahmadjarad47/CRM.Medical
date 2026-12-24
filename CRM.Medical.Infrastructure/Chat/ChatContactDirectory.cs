using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Chat;

/// <summary>Finds the users someone has a working relationship with: same role group, created by them, or shared requests.</summary>
public sealed class ChatContactDirectory(MedicalDbContext db)
{
    public async Task<IReadOnlyList<string>> GetActiveUserIdsInRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        return await (
            from user in db.Users.AsNoTracking()
            join userRole in db.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
            join role in db.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where user.IsActive && role.Name == roleName
            orderby user.FullName
            select user.Id)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetCreatedUserIdsAsync(string actorUserId, CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking()
            .Where(user => user.IsActive && user.CreatedByUserId == actorUserId)
            .OrderBy(user => user.FullName)
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetDoctorRelatedPatientIdsAsync(string doctorUserId, CancellationToken cancellationToken)
    {
        var directPatientIds = await db.TestRequests.AsNoTracking()
            .Where(request => request.DoctorId == doctorUserId && request.DirectPatientId != null)
            .Select(request => request.DirectPatientId!)
            .Distinct()
            .ToListAsync(cancellationToken);

        return directPatientIds.Distinct(StringComparer.Ordinal).ToList();
    }

    public async Task<IReadOnlyList<string>> GetLabRelatedPatientIdsAsync(string labUserId, CancellationToken cancellationToken)
    {
        var directPatientIds = await db.TestRequests.AsNoTracking()
            .Where(request => request.LabClientId == labUserId && request.DirectPatientId != null)
            .Select(request => request.DirectPatientId!)
            .Distinct()
            .ToListAsync(cancellationToken);

        return directPatientIds.Distinct(StringComparer.Ordinal).ToList();
    }

    public async Task<IReadOnlyList<string>> GetPatientRelatedProviderIdsAsync(string patientUserId, CancellationToken cancellationToken)
    {
        var providers = await db.TestRequests.AsNoTracking()
            .Where(request => request.DirectPatientId == patientUserId
                || (request.ExternalPatient != null && request.ExternalPatient.LinkedDirectPatientId == patientUserId))
            .Select(request => new { request.DoctorId, request.LabClientId })
            .Distinct()
            .ToListAsync(cancellationToken);

        return providers
            .SelectMany(x => new[] { x.DoctorId, x.LabClientId })
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    public async Task<IReadOnlyList<string>> GetAllActiveUserIdsExceptAsync(string userId, CancellationToken cancellationToken) =>
        await db.Users.AsNoTracking()
            .Where(user => user.IsActive && user.Id != userId)
            .OrderBy(user => user.FullName)
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> FilterToActiveUserIdsAsync(
        IEnumerable<string> userIds,
        CancellationToken cancellationToken)
    {
        var distinctIds = userIds
            .Where(static id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (distinctIds.Length == 0)
            return [];

        return await db.Users.AsNoTracking()
            .Where(user => user.IsActive && distinctIds.Contains(user.Id))
            .OrderBy(user => user.FullName)
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);
    }
}
