using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.UpdateStoreSettings;

public sealed class UpdateStoreSettingsCommandHandler(IStoreSettingsService service)
    : IRequestHandler<UpdateStoreSettingsCommand, StoreSettingDto>
{
    public Task<StoreSettingDto> Handle(UpdateStoreSettingsCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request.Request, cancellationToken);
}
