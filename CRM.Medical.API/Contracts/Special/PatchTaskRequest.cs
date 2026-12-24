namespace CRM.Medical.API.Contracts.Special;

public sealed record PatchTaskRequest(string? Title, string? Description, DateOnly? DueDate, TimeOnly? DueTime, bool DueTimeSpecified, bool? ReminderEnabled, bool? Completed);
