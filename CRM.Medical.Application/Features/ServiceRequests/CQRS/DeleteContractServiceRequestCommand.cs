using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record DeleteContractServiceRequestCommand(int Id) : IRequest;
