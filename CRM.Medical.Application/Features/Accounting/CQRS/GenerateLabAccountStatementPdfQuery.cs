using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record GenerateLabAccountStatementPdfQuery(string LabClientId, DateTime From, DateTime To) : IRequest<byte[]>;
