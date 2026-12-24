using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record DeleteInsuranceApprovalRequestCommand(int Id) : IRequest;
