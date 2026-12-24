namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

public sealed record SpecialExpenseDto(string Id, string Date, decimal Amount, string ExpenseType, string Note, DateTime CreatedAt);
