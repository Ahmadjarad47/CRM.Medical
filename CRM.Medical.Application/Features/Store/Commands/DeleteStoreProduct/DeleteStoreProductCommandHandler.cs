using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.DeleteStoreProduct;

public sealed class DeleteStoreProductCommandHandler(IStoreProductAdminService service)
    : IRequestHandler<DeleteStoreProductCommand>
{
    public Task Handle(DeleteStoreProductCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
