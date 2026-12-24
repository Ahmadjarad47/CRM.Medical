using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;

namespace CRM.Medical.Application.Features.Accounting.Services;

public interface ILabAccountStatementService
{
    Task<LabAccountStatementDto> GetStatementAsync(
        string labClientId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<byte[]> GenerateStatementPdfAsync(
        string labClientId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<LabAccountStatementFileDto> UploadStatementPdfAsync(UploadLabAccountStatementPdfCommand command, CancellationToken cancellationToken);
}
