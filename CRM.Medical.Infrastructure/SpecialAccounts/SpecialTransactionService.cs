using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.SpecialAccounts.DTOs;
using CRM.Medical.Application.Features.SpecialAccounts.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.SpecialAccounts;

public sealed class SpecialTransactionService(MedicalDbContext db) : ISpecialTransactionService
{
    private const string Payment = "payment";
    private const string Expense = "expense";

    public async Task<IReadOnlyList<SpecialPaymentDto>> ListPaymentsAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var rows = await ListAsync(userId, Payment, from, to, cancellationToken);
        return rows.Select(MapPayment).ToList();
    }

    public async Task<SpecialPaymentDto> CreatePaymentAsync(
        string userId, SaveSpecialTransactionInput input, CancellationToken cancellationToken) =>
        MapPayment(await CreateAsync(userId, Payment, input, "Description", cancellationToken));

    public async Task<IReadOnlyList<SpecialExpenseDto>> ListExpensesAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var rows = await ListAsync(userId, Expense, from, to, cancellationToken);
        return rows.Select(MapExpense).ToList();
    }

    public async Task<SpecialExpenseDto> CreateExpenseAsync(
        string userId, SaveSpecialTransactionInput input, CancellationToken cancellationToken) =>
        MapExpense(await CreateAsync(userId, Expense, input, "ExpenseType", cancellationToken));

    public async Task<SpecialStatementDto> GetStatementAsync(
        string userId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var rows = await ListAsync(userId, null, from, to, cancellationToken);
        var payments = rows.Where(x => x.Type == Payment).Select(MapPayment).ToList();
        var expenses = rows.Where(x => x.Type == Expense).Select(MapExpense).ToList();
        var totalPayments = payments.Sum(x => x.Amount);
        var totalExpenses = expenses.Sum(x => x.Amount);
        return new SpecialStatementDto(
            payments, expenses, totalPayments, totalExpenses, totalPayments - totalExpenses);
    }

    private Task<List<SpecialAccountTransaction>> ListAsync(
        string userId, string? type, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var query = db.SpecialAccountTransactions.AsNoTracking().Where(x => x.UserId == userId);
        if (type is not null)
            query = query.Where(x => x.Type == type);
        if (from.HasValue)
            query = query.Where(x => x.Date >= from.Value);
        if (to.HasValue)
            query = query.Where(x => x.Date <= to.Value);
        return query.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToListAsync(cancellationToken);
    }

    private async Task<SpecialAccountTransaction> CreateAsync(
        string userId,
        string type,
        SaveSpecialTransactionInput input,
        string categoryField,
        CancellationToken cancellationToken)
    {
        if (input.Amount <= 0)
            throw new ApplicationBadRequestException("Amount must be greater than zero.");

        var entity = new SpecialAccountTransaction
        {
            UserId = userId,
            Type = type,
            Date = input.Date,
            Amount = input.Amount,
            Category = InputGuard.Required(input.Category, categoryField),
            Note = input.Note?.Trim()
        };
        db.SpecialAccountTransactions.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    private static SpecialPaymentDto MapPayment(SpecialAccountTransaction x) =>
        new($"pay-{x.Id}", x.Date.ToString("yyyy-MM-dd"), x.Amount, x.Category, x.Note ?? string.Empty, x.CreatedAt);

    private static SpecialExpenseDto MapExpense(SpecialAccountTransaction x) =>
        new($"exp-{x.Id}", x.Date.ToString("yyyy-MM-dd"), x.Amount, x.Category, x.Note ?? string.Empty, x.CreatedAt);
}
