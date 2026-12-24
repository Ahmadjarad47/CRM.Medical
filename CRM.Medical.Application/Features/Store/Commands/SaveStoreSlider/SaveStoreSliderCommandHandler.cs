using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreSlider;

public sealed class SaveStoreSliderCommandHandler(IStoreSliderService service)
    : IRequestHandler<SaveStoreSliderCommand, StoreSliderDto>
{
    public Task<StoreSliderDto> Handle(SaveStoreSliderCommand request, CancellationToken cancellationToken) =>
        request.Id is { } id
            ? service.UpdateAsync(id, request, cancellationToken)
            : service.CreateAsync(request, cancellationToken);
}
