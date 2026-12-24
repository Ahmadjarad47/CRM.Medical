using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class SaveLabAccountPaymentCommandHandler(ILabAccountPaymentService service) : IRequestHandler<SaveLabAccountPaymentCommand, LabAccountPaymentDto>
{
    public Task<LabAccountPaymentDto> Handle(SaveLabAccountPaymentCommand r, CancellationToken ct) =>
        r.Id is null
            ? service.CreatePaymentAsync(r, ct)
            : service.UpdatePaymentAsync(r.Id.Value, r, ct);
}
