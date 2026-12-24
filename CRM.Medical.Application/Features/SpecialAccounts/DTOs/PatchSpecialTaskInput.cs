namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

/// <summary>Only the values that are set are changed; <c>DueTimeSpecified</c> allows clearing the due time.</summary>
public sealed record PatchSpecialTaskInput(
    string? Title,
    string? Description,
    DateOnly? DueDate,
    TimeOnly? DueTime,
    bool DueTimeSpecified,
    bool? ReminderEnabled,
    bool? Completed);
