namespace CRM.Medical.API.Contracts.Special;

public sealed record SaveTaskRequest(string Title, string? Description, DateOnly DueDate, TimeOnly? DueTime, bool ReminderEnabled);
