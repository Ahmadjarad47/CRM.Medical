using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class GetLabAccountStatementQueryHandler(ILabAccountStatementService service) : IRequestHandler<GetLabAccountStatementQuery, LabAccountStatementDto>
{
    public Task<LabAccountStatementDto> Handle(GetLabAccountStatementQuery request, CancellationToken cancellationToken) =>
        service.GetStatementAsync(request.LabClientId, request.From, request.To, cancellationToken);
}
