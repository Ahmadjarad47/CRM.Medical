namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

/// <param name="Category">The payment description or the expense type.</param>
public sealed record SaveSpecialTransactionInput(DateOnly Date, decimal Amount, string? Category, string? Note);
