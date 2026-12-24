using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Appointments.DTOs;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Lists appointments: admins see everyone's, patients what they booked, providers their own.</summary>
public sealed class AppointmentReader(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    AppointmentAccess access)
{
    public async Task<IReadOnlyList<AppointmentDto>> ListAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        string? userId,
        string? status,
        CancellationToken cancellationToken)
    {
        if (fromUtc > toUtc)
            throw new ApplicationBadRequestException("FromUtc must be less than or equal to ToUtc.");

        var query = ApplyScope(db.Appointments.AsNoTracking(), userId);
        if (fromUtc.HasValue)
            query = query.Where(x => x.StartTime >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(x => x.EndTime <= toUtc.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim();
            query = query.Where(x => x.Status == normalizedStatus);
        }

        var rows = await query.OrderByDescending(x => x.StartTime).ToListAsync(cancellationToken);
        return rows.Select(AppointmentMapping.Map).ToList();
    }

    private IQueryable<Appointment> ApplyScope(IQueryable<Appointment> query, string? userId)
    {
        var targetUserId = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
        if (access.IsAdmin())
            return targetUserId is null ? query : query.Where(x => x.ProviderUserId == targetUserId);

        var actorId = currentUser.GetRequiredUserId();
        if (targetUserId is not null && targetUserId != actorId)
            throw new ApplicationForbiddenException("You can only list your own appointments.");

        return currentUser.IsInRole(UserRoles.Patient)
            ? query.Where(x => x.CreatedByUserId == actorId)
            : query.Where(x => x.ProviderUserId == actorId);
    }
}
