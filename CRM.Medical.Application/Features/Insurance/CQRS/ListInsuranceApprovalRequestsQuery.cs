using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Domain.Enums;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record ListInsuranceApprovalRequestsQuery(int Page, int PageSize, InsuranceApprovalRequestStatus? Status, string? Search) : IRequest<PagedResult<InsuranceApprovalRequestDto>>;
