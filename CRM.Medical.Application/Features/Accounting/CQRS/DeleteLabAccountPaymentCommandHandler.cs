using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class DeleteLabAccountPaymentCommandHandler(ILabAccountPaymentService service) : IRequestHandler<DeleteLabAccountPaymentCommand>
{
    public Task Handle(DeleteLabAccountPaymentCommand request, CancellationToken cancellationToken) =>
        service.DeletePaymentAsync(request.Id, cancellationToken);
}
