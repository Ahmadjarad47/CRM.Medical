using CRM.Medical.Application.Features.Insurance.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record GetInsuranceApprovalRequestQuery(int Id) : IRequest<InsuranceApprovalRequestDetailsDto>;
