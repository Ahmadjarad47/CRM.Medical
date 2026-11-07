namespace CRM.Medical.Infrastructure.Configuration;

public sealed class WhatsAppOtpOptions
{
    public const string SectionName = "WhatsAppOtp";
    public bool Enabled { get; init; }
    public bool Required { get; init; }
    public string AccessToken { get; init; } = string.Empty;
    public string PhoneNumberId { get; init; } = string.Empty;
    public string ApiVersion { get; init; } = "v21.0";
    public int ExpiryMinutes { get; init; } = 5;
}
