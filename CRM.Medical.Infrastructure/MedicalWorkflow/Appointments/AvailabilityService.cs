using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Availabilities.CQRS;
using CRM.Medical.Application.Features.Availabilities.DTOs;
using CRM.Medical.Application.Features.Availabilities.Services;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class AvailabilityService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser) : IAvailabilityService
{
    public async Task<IReadOnlyList<AvailabilityDto>> ListAsync(string? userId, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var query = db.Availabilities
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            var targetUserId = userId.Trim();
            query = query.Where(x => x.UserId == targetUserId);
        }

        var rows = await query
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return rows.Select(Map).ToList();
    }

    public async Task<AvailabilityDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var entity = await db.Availabilities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Availability '{id}' was not found.");

        return Map(entity);
    }

    public async Task<AvailabilityDto> CreateAsync(CreateAvailabilityCommand command, CancellationToken cancellationToken)
    {
        EnsureAdminCanMutate();

        AvailabilityRules.Validate(command.DayOfWeek, command.StartTime, command.EndTime, command.SlotDuration);

        var actorUserId = currentUser.GetRequiredUserId();
        await EnsureNoWindowOverlapAsync(actorUserId, command.DayOfWeek, command.StartTime, command.EndTime, null, cancellationToken);

        var entity = new Availability
        {
            UserId = actorUserId,
            DayOfWeek = command.DayOfWeek,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            SlotDuration = command.SlotDuration,
            IsActive = command.IsActive,
            CreatedByUserId = actorUserId
        };

        db.Availabilities.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task UpdateAsync(UpdateAvailabilityCommand command, CancellationToken cancellationToken)
    {
        EnsureAdminCanMutate();

        AvailabilityRules.Validate(command.DayOfWeek, command.StartTime, command.EndTime, command.SlotDuration);

        var entity = await FindAsync(command.Id, cancellationToken);

        await EnsureNoWindowOverlapAsync(entity.UserId, command.DayOfWeek, command.StartTime, command.EndTime, command.Id, cancellationToken);
        entity.DayOfWeek = command.DayOfWeek;
        entity.StartTime = command.StartTime;
        entity.EndTime = command.EndTime;
        entity.SlotDuration = command.SlotDuration;
        entity.IsActive = command.IsActive;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        EnsureAdminCanMutate();

        var entity = await FindAsync(id, cancellationToken);

        db.Availabilities.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNoWindowOverlapAsync(
        string userId,
        DayOfWeek dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        var hasOverlap = await db.Availabilities
            .AsNoTracking()
            .AnyAsync(
                x => x.UserId == userId &&
                     x.DayOfWeek == dayOfWeek &&
                     x.Id != (excludeId ?? 0) &&
                     startTime < x.EndTime &&
                     endTime > x.StartTime,
                cancellationToken);

        if (hasOverlap)
            throw new ApplicationConflictException("The availability window overlaps an existing record for this user/day.");
    }

    private async Task<Availability> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.Availabilities.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Availability '{id}' was not found.");

    private void EnsureAdminCanMutate()
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        if (!currentUser.IsInRole(UserRoles.Admin))
            throw new ApplicationForbiddenException("Only Admin can create, update, or delete availability.");
    }

    private static AvailabilityDto Map(Availability entity) =>
        new(
            entity.Id,
            entity.UserId,
            entity.DayOfWeek,
            entity.StartTime,
            entity.EndTime,
            entity.SlotDuration,
            entity.IsActive,
            entity.CreatedAt,
            entity.UpdatedAt);
}
