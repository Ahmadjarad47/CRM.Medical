using CRM.Medical.Domain.Enums;

namespace CRM.Medical.API.Contracts.Store;

public sealed record CheckoutRequest(PaymentMethod PaymentMethod, string? Notes);
