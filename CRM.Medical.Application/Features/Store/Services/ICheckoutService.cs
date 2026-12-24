using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.Services;

public interface ICheckoutService
{
    Task<StoreOrderDetailsDto> CheckoutAsync(
        string labClientId,
        PaymentMethod paymentMethod,
        string? notes,
        CancellationToken cancellationToken);
}
