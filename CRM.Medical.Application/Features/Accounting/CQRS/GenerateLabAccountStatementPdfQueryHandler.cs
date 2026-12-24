using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class GenerateLabAccountStatementPdfQueryHandler(ILabAccountStatementService service) : IRequestHandler<GenerateLabAccountStatementPdfQuery, byte[]>
{
    public Task<byte[]> Handle(GenerateLabAccountStatementPdfQuery request, CancellationToken cancellationToken) =>
        service.GenerateStatementPdfAsync(request.LabClientId, request.From, request.To, cancellationToken);
}
