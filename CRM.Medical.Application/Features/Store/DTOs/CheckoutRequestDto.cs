using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record CheckoutRequestDto(PaymentMethod PaymentMethod, string? Notes);
