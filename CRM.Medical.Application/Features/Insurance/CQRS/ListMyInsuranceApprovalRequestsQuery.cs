using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Insurance.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record ListMyInsuranceApprovalRequestsQuery(string PatientId, int Page, int PageSize) : IRequest<PagedResult<InsuranceApprovalRequestDto>>;
