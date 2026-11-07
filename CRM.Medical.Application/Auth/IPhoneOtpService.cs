namespace CRM.Medical.Application.Auth;

public interface IPhoneOtpService
{
    bool IsEnabled { get; }
    bool IsRequired { get; }
    Task RequestAsync(string phoneNumber, CancellationToken cancellationToken);
    Task<string> VerifyAsync(string phoneNumber, string code, CancellationToken cancellationToken);
    Task EnsureVerifiedAsync(string? phoneNumber, string? verificationToken, CancellationToken cancellationToken);
}
