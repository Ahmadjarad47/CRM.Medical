namespace CRM.Medical.API.Contracts.Special;

public sealed record CreateExpenseRequest(DateOnly Date, decimal Amount, string ExpenseType, string? Note);
