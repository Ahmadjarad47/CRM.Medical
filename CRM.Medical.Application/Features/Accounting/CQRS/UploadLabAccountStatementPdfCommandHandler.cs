using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class UploadLabAccountStatementPdfCommandHandler(ILabAccountStatementService service) : IRequestHandler<UploadLabAccountStatementPdfCommand, LabAccountStatementFileDto>
{
    public Task<LabAccountStatementFileDto> Handle(UploadLabAccountStatementPdfCommand request, CancellationToken cancellationToken) =>
        service.UploadStatementPdfAsync(request, cancellationToken);
}
