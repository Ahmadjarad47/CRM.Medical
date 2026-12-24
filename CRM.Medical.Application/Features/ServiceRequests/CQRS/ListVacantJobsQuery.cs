using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record ListVacantJobsQuery(int Page, int PageSize, bool IncludeInactive) : IRequest<PagedResult<VacantJobDto>>;
