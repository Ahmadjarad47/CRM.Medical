using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CRM.Medical.Application.Auth;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Infrastructure.Configuration;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace CRM.Medical.Infrastructure.Auth;

internal sealed class PhoneOtpService(
    IDistributedCache cache,
    IHttpClientFactory httpClientFactory,
    IOptions<WhatsAppOtpOptions> options) : IPhoneOtpService
{
    private readonly WhatsAppOtpOptions _options = options.Value;
    public bool IsEnabled => _options.Enabled && !string.IsNullOrWhiteSpace(_options.AccessToken) && !string.IsNullOrWhiteSpace(_options.PhoneNumberId);
    public bool IsRequired => _options.Required;

    public async Task RequestAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        if (!IsEnabled) throw new ApplicationBadRequestException("WhatsApp verification is not configured.");
        var phone = Normalize(phoneNumber);
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var record = new OtpRecord(Hash(code), 0);
        await cache.SetStringAsync(OtpKey(phone), JsonSerializer.Serialize(record), OtpExpiration(), cancellationToken);

        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.AccessToken);
        var response = await client.PostAsJsonAsync(
            $"https://graph.facebook.com/{_options.ApiVersion}/{_options.PhoneNumberId}/messages",
            new
            {
                messaging_product = "whatsapp",
                to = phone.TrimStart('+'),
                type = "text",
                text = new { body = $"رمز التحقق في مخبر المتوالي: {code}. صالح لمدة {_options.ExpiryMinutes} دقائق." }
            }, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new ApplicationBadRequestException("Unable to send the WhatsApp verification code.");
    }

    public async Task<string> VerifyAsync(string phoneNumber, string code, CancellationToken cancellationToken)
    {
        var phone = Normalize(phoneNumber);
        var json = await cache.GetStringAsync(OtpKey(phone), cancellationToken)
            ?? throw new ApplicationBadRequestException("The verification code has expired.");
        var record = JsonSerializer.Deserialize<OtpRecord>(json)
            ?? throw new ApplicationBadRequestException("Invalid verification code.");
        if (record.Attempts >= 5) throw new ApplicationBadRequestException("Too many verification attempts.");
        if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(record.CodeHash), Convert.FromHexString(Hash(code))))
        {
            await cache.SetStringAsync(
                OtpKey(phone),
                JsonSerializer.Serialize(record with { Attempts = record.Attempts + 1 }),
                OtpExpiration(),
                cancellationToken);
            throw new ApplicationBadRequestException("Invalid verification code.");
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await cache.SetStringAsync(VerifiedKey(phone), Hash(token), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20)
        }, cancellationToken);
        await cache.RemoveAsync(OtpKey(phone), cancellationToken);
        return token;
    }

    public async Task EnsureVerifiedAsync(string? phoneNumber, string? verificationToken, CancellationToken cancellationToken)
    {
        if (!IsRequired) return;
        if (!IsEnabled) throw new ApplicationBadRequestException("WhatsApp verification is required but not configured.");
        if (string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(verificationToken))
            throw new ApplicationBadRequestException("Phone verification is required.");
        var phone = Normalize(phoneNumber);
        var expected = await cache.GetStringAsync(VerifiedKey(phone), cancellationToken);
        if (expected is null || !CryptographicOperations.FixedTimeEquals(Convert.FromHexString(expected), Convert.FromHexString(Hash(verificationToken))))
            throw new ApplicationBadRequestException("Phone verification is invalid or expired.");
        await cache.RemoveAsync(VerifiedKey(phone), cancellationToken);
    }

    private static string Normalize(string value)
    {
        var normalized = new string(value.Trim().Where(c => char.IsDigit(c) || c == '+').ToArray());
        if (normalized.Length < 8) throw new ApplicationBadRequestException("A valid phone number is required.");
        return normalized.StartsWith('+') ? normalized : $"+{normalized}";
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private DistributedCacheEntryOptions OtpExpiration() => new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(Math.Clamp(_options.ExpiryMinutes, 2, 15))
    };
    private static string OtpKey(string phone) => $"phone-otp:{Hash(phone)}";
    private static string VerifiedKey(string phone) => $"phone-verified:{Hash(phone)}";
    private sealed record OtpRecord(string CodeHash, int Attempts);
}
