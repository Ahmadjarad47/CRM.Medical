using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;

namespace CRM.Medical.Application.Features.Accounting.Services;

public interface IAccountingSettingsService
{
    Task<AccountingPageSettingDto> GetSettingsAsync(CancellationToken cancellationToken);

    Task<AccountingPageSettingDto> UpdateSettingsAsync(UpdateAccountingSettingsCommand command, CancellationToken cancellationToken);
}
