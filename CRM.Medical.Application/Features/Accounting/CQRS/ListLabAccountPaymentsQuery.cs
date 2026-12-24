using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Accounting.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record ListLabAccountPaymentsQuery(string? LabClientId, DateTime? From, DateTime? To, int Page, int PageSize) : IRequest<PagedResult<LabAccountPaymentDto>>;
