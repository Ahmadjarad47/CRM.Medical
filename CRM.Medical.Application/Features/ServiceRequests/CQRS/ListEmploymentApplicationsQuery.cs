using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record ListEmploymentApplicationsQuery(int Page, int PageSize, string? Status) : IRequest<PagedResult<EmploymentApplicationRequestDto>>;
