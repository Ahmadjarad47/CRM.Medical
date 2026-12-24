using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record UpdateContractServiceRequestStatusCommand(int Id, string Status, string? Notes) : IRequest<ContractServiceRequestDto>;
