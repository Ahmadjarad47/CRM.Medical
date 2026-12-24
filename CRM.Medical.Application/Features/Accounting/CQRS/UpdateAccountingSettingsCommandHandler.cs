using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class UpdateAccountingSettingsCommandHandler(IAccountingSettingsService service) : IRequestHandler<UpdateAccountingSettingsCommand, AccountingPageSettingDto>
{
    public Task<AccountingPageSettingDto> Handle(UpdateAccountingSettingsCommand r, CancellationToken ct) =>
        service.UpdateSettingsAsync(r, ct);
}
