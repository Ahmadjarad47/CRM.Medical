using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;

namespace CRM.Medical.Application.Features.Accounting.Services;

public interface ILabAccountPaymentService
{
    Task<PagedResult<LabAccountPaymentDto>> ListPaymentsAsync(
        string? labClientId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<LabAccountPaymentDto> CreatePaymentAsync(SaveLabAccountPaymentCommand command, CancellationToken cancellationToken);

    Task<LabAccountPaymentDto> UpdatePaymentAsync(int id, SaveLabAccountPaymentCommand command, CancellationToken cancellationToken);

    Task DeletePaymentAsync(int id, CancellationToken cancellationToken);
}
