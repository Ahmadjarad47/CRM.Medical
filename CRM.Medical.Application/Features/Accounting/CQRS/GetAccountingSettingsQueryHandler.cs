using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed class GetAccountingSettingsQueryHandler(IAccountingSettingsService service) : IRequestHandler<GetAccountingSettingsQuery, AccountingPageSettingDto>
{
    public Task<AccountingPageSettingDto> Handle(GetAccountingSettingsQuery request, CancellationToken cancellationToken) =>
        service.GetSettingsAsync(cancellationToken);
}
