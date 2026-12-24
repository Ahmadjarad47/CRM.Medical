namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

public sealed record SpecialStatementDto(
    IReadOnlyList<SpecialPaymentDto> Payments,
    IReadOnlyList<SpecialExpenseDto> Expenses,
    decimal TotalPayments,
    decimal TotalExpenses,
    decimal Balance);
