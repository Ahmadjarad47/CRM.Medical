namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

public sealed record SpecialTaskDto(string Id, string Title, string Description, string DueDate, string DueTime, bool ReminderEnabled, bool Completed, DateTime CreatedAt);
