namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record StoreSettingDto(
    int Id,
    string AnnouncementHeader,
    string ServiceTitle,
    string ServiceDescription,
    decimal DeliveryFee,
    string DeliveryDurationText,
    bool CashOnDeliveryEnabled,
    bool OnlinePaymentEnabled);
