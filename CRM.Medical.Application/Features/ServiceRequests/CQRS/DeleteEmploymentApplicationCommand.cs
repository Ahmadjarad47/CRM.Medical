using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record DeleteEmploymentApplicationCommand(int Id) : IRequest;
