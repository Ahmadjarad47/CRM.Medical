using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record SubmitClientJoinRequestCommand(string ManagerName, string LabName, string MobileNumber, string Email, string Address, string? AdditionalInfo) : IRequest<ServiceRequestSubmissionResponseDto>;
