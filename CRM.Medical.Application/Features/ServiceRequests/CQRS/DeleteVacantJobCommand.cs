using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record DeleteVacantJobCommand(int Id) : IRequest;
