using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Domain.Entities.Accounting;

namespace CRM.Medical.Infrastructure.Accounting;

internal static class AccountingMapping
{
    public static AccountingPageSettingDto MapSettings(AccountingPageSetting settings) =>
        new(
            settings.Id,
            settings.AnnouncementTextAr,
            settings.AnnouncementTextEn,
            settings.TitleAr,
            settings.TitleEn,
            settings.DescriptionAr,
            settings.DescriptionEn,
            settings.IsActive,
            settings.CreatedAt,
            settings.UpdatedAt);

    public static LabAccountPaymentDto MapPayment(LabAccountPayment payment) =>
        new(
            payment.Id,
            payment.LabClientId,
            payment.LabClient.FullName,
            payment.Amount,
            payment.PaidAt,
            payment.PaymentMethod,
            payment.ReferenceNumber,
            payment.Notes,
            payment.CreatedAt);

    public static LabAccountStatementFileDto MapStatementFile(LabAccountStatementFile file) =>
        new(
            file.Id,
            file.LabClientId,
            file.LabClient.FullName,
            file.PeriodFrom,
            file.PeriodTo,
            file.FileUrl,
            file.OriginalFileName,
            file.Notes,
            file.CreatedAt);
}
