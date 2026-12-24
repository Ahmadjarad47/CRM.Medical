using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.DeleteStoreSlider;

public sealed class DeleteStoreSliderCommandHandler(IStoreSliderService service)
    : IRequestHandler<DeleteStoreSliderCommand>
{
    public Task Handle(DeleteStoreSliderCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
