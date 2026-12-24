using CRM.Medical.Application.Features.Accounting.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record UpdateAccountingSettingsCommand(string AnnouncementTextAr, string AnnouncementTextEn, string TitleAr, string TitleEn, string DescriptionAr, string DescriptionEn, bool IsActive) : IRequest<AccountingPageSettingDto>;
