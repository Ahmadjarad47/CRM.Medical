using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.SpecialAccounts.DTOs;
using CRM.Medical.Application.Features.SpecialAccounts.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.SpecialAccounts;

public sealed class SpecialTaskService(MedicalDbContext db) : ISpecialTaskService
{
    private const string PublicIdPrefix = "task-";

    public async Task<IReadOnlyList<SpecialTaskDto>> ListAsync(string userId, CancellationToken cancellationToken)
    {
        var rows = await db.SpecialAccountTasks.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.DueDate).ThenBy(x => x.DueTime)
            .ToListAsync(cancellationToken);
        return rows.Select(MapTask).ToList();
    }

    public async Task<SpecialTaskDto> CreateAsync(
        string userId, CreateSpecialTaskInput input, CancellationToken cancellationToken)
    {
        var entity = new SpecialAccountTask
        {
            UserId = userId,
            Title = InputGuard.Required(input.Title, "Title"),
            Description = input.Description?.Trim(),
            DueDate = input.DueDate,
            DueTime = input.DueTime,
            ReminderEnabled = input.ReminderEnabled
        };
        db.SpecialAccountTasks.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return MapTask(entity);
    }

    public async Task<SpecialTaskDto> UpdateAsync(
        string userId, string taskId, PatchSpecialTaskInput input, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(userId, taskId, cancellationToken);
        if (input.Title is not null)
            entity.Title = InputGuard.Required(input.Title, "Title");
        if (input.Description is not null)
            entity.Description = input.Description.Trim();
        if (input.DueTimeSpecified)
            entity.DueTime = input.DueTime;
        entity.DueDate = input.DueDate ?? entity.DueDate;
        entity.ReminderEnabled = input.ReminderEnabled ?? entity.ReminderEnabled;
        entity.Completed = input.Completed ?? entity.Completed;

        // A new schedule means the reminder has to go out again.
        if (input.DueDate.HasValue || input.DueTimeSpecified || input.ReminderEnabled.HasValue)
            entity.ReminderSent = false;

        await db.SaveChangesAsync(cancellationToken);
        return MapTask(entity);
    }

    public async Task DeleteAsync(string userId, string taskId, CancellationToken cancellationToken)
    {
        db.SpecialAccountTasks.Remove(await FindAsync(userId, taskId, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<SpecialAccountTask> FindAsync(string userId, string taskId, CancellationToken cancellationToken)
    {
        var number = taskId.StartsWith(PublicIdPrefix, StringComparison.OrdinalIgnoreCase)
            ? taskId[PublicIdPrefix.Length..]
            : taskId;
        var entity = int.TryParse(number, out var id)
            ? await db.SpecialAccountTasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken)
            : null;
        return entity ?? throw new ApplicationNotFoundException("Task not found.");
    }

    private static SpecialTaskDto MapTask(SpecialAccountTask x) =>
        new($"task-{x.Id}", x.Title, x.Description ?? string.Empty, x.DueDate.ToString("yyyy-MM-dd"), x.DueTime?.ToString("HH:mm") ?? string.Empty, x.ReminderEnabled, x.Completed, x.CreatedAt);
}
