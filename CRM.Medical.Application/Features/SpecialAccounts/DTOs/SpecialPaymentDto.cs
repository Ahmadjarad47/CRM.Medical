namespace CRM.Medical.Application.Features.SpecialAccounts.DTOs;

public sealed record SpecialPaymentDto(string Id, string Date, decimal Amount, string Description, string Note, DateTime CreatedAt);
