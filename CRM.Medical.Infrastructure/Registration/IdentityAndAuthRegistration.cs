using CRM.Medical.Application.Auth;
using CRM.Medical.Application.Features.Users.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Auth;
using CRM.Medical.Infrastructure.Configuration;
using CRM.Medical.Infrastructure.Email;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>ASP.NET Core Identity (JWT only, no cookies), tokens, OTP and account e-mails.</summary>
internal static class IdentityAndAuthRegistration
{
    public static IServiceCollection AddIdentityAndAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<WhatsAppOtpOptions>(configuration.GetSection(WhatsAppOtpOptions.SectionName));

        // AddIdentityCore avoids cookie auth — keeps it pure JWT for APIs.
        services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false; // set to true when email infra is ready
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddSignInManager()
            .AddEntityFrameworkStores<MedicalDbContext>()
            .AddDefaultTokenProviders();

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IUserCredentialValidator, UserCredentialValidator>();
        services.AddScoped<IPhoneOtpService, PhoneOtpService>();
        services.AddScoped<IUserManagementAccess, UserManagementAccessService>();

        // Logging stand-ins until a real e-mail provider is configured.
        services.AddScoped<IEmailVerificationSender, LoggingEmailVerificationSender>();
        services.AddScoped<IPasswordResetSender, LoggingPasswordResetSender>();
        services.AddScoped<IAccountDeletionSender, LoggingAccountDeletionSender>();

        return services;
    }
}
