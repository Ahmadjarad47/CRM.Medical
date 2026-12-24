using CRM.Medical.Application.Features.SpecialAccounts.DTOs;

namespace CRM.Medical.Application.Features.SpecialAccounts.Services;

/// <summary>Payments and expenses of one special account.</summary>
public interface ISpecialTransactionService
{
    Task<IReadOnlyList<SpecialPaymentDto>> ListPaymentsAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);

    Task<SpecialPaymentDto> CreatePaymentAsync(
        string userId, SaveSpecialTransactionInput input, CancellationToken cancellationToken);

    Task<IReadOnlyList<SpecialExpenseDto>> ListExpensesAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);

    Task<SpecialExpenseDto> CreateExpenseAsync(
        string userId, SaveSpecialTransactionInput input, CancellationToken cancellationToken);

    Task<SpecialStatementDto> GetStatementAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);
}
