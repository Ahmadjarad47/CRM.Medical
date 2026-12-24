using CRM.Medical.Application.Features.Accounting.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record GetLabAccountStatementQuery(string LabClientId, DateTime From, DateTime To) : IRequest<LabAccountStatementDto>;
