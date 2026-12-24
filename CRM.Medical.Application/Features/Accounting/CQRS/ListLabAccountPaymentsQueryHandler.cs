using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class ListLabAccountPaymentsQueryHandler(ILabAccountPaymentService service) : IRequestHandler<ListLabAccountPaymentsQuery, PagedResult<LabAccountPaymentDto>>
{
    public Task<PagedResult<LabAccountPaymentDto>> Handle(ListLabAccountPaymentsQuery request, CancellationToken cancellationToken) =>
        service.ListPaymentsAsync(request.LabClientId, request.From, request.To, request.Page, request.PageSize, cancellationToken);
}
