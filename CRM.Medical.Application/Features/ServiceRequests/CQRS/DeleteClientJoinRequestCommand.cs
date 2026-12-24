using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record DeleteClientJoinRequestCommand(int Id) : IRequest;
