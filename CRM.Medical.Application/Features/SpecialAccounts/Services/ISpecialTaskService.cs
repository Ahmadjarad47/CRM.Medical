using CRM.Medical.Application.Features.SpecialAccounts.DTOs;

namespace CRM.Medical.Application.Features.SpecialAccounts.Services;

/// <summary>The personal to-do list of one special account.</summary>
public interface ISpecialTaskService
{
    Task<IReadOnlyList<SpecialTaskDto>> ListAsync(string userId, CancellationToken cancellationToken);

    Task<SpecialTaskDto> CreateAsync(string userId, CreateSpecialTaskInput input, CancellationToken cancellationToken);

    /// <param name="taskId">The numeric id, with or without the public "task-" prefix.</param>
    Task<SpecialTaskDto> UpdateAsync(
        string userId, string taskId, PatchSpecialTaskInput input, CancellationToken cancellationToken);

    Task DeleteAsync(string userId, string taskId, CancellationToken cancellationToken);
}
