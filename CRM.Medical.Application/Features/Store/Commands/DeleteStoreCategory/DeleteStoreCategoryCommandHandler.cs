using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.DeleteStoreCategory;

public sealed class DeleteStoreCategoryCommandHandler(IStoreCategoryAdminService service)
    : IRequestHandler<DeleteStoreCategoryCommand>
{
    public Task Handle(DeleteStoreCategoryCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
