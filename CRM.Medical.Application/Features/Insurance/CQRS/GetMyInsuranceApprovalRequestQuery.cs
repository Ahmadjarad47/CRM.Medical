using CRM.Medical.Application.Features.Insurance.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record GetMyInsuranceApprovalRequestQuery(string PatientId, int Id) : IRequest<InsuranceApprovalRequestDetailsDto>;
