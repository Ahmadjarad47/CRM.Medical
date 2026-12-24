using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record DeleteLabAccountPaymentCommand(int Id) : IRequest;
