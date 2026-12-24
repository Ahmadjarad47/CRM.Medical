namespace CRM.Medical.API.Contracts.Special;

public sealed record CreatePaymentRequest(DateOnly Date, decimal Amount, string Description, string? Note);
