using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Domain.Enums;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record SubmitContractServiceRequestCommand(ContractRequestType ContractType, string ResponsibleName, string? OrganizationName, int ExpectedSubscribersCount, string ContactNumber, string Email, string Address, ContractDuration ContractDuration, string? AdditionalInfo) : IRequest<ServiceRequestSubmissionResponseDto>;
