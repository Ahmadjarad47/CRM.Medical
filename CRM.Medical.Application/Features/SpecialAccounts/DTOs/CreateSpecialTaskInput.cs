namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

public sealed record CreateSpecialTaskInput(
    string? Title,
    string? Description,
    DateOnly DueDate,
    TimeOnly? DueTime,
    bool ReminderEnabled);
