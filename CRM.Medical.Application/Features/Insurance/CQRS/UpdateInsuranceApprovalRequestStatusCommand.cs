using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Domain.Enums;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record UpdateInsuranceApprovalRequestStatusCommand(int Id, InsuranceApprovalRequestStatus Status, string? Notes, string? RejectionReason) : IRequest<InsuranceApprovalRequestDetailsDto>;
