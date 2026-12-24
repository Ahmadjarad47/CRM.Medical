using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.DeleteStoreBanner;

public sealed class DeleteStoreBannerCommandHandler(IStoreBannerService service)
    : IRequestHandler<DeleteStoreBannerCommand>
{
    public Task Handle(DeleteStoreBannerCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
