using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreBanner;

public sealed class SaveStoreBannerCommandHandler(IStoreBannerService service)
    : IRequestHandler<SaveStoreBannerCommand, StoreBannerDto>
{
    public Task<StoreBannerDto> Handle(SaveStoreBannerCommand request, CancellationToken cancellationToken) =>
        request.Id is { } id
            ? service.UpdateAsync(id, request, cancellationToken)
            : service.CreateAsync(request, cancellationToken);
}
