using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Finds the user account behind a test request's patient, direct or linked external.</summary>
public sealed class WorkflowPatientResolver(MedicalDbContext db)
{
    public async Task<string?> ResolveUserIdAsync(TestRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.DirectPatientId))
            return request.DirectPatientId.Trim();
        if (request.ExternalPatientId is not { } externalPatientId)
            return null;

        var linkedUserId = await db.ExternalPatients
            .AsNoTracking()
            .Where(x => x.Id == externalPatientId)
            .Select(x => x.LinkedDirectPatientId)
            .FirstOrDefaultAsync(cancellationToken);

        return InputGuard.TrimToNull(linkedUserId);
    }

    /// <summary>Drops blanks and duplicates from a recipient list.</summary>
    public static IReadOnlyCollection<string> Recipients(params string?[] userIds) =>
        userIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
}
