using CRM.Medical.Application.Features.Chat.Persistence;
using CRM.Medical.Application.Features.Chat.Services;
using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Infrastructure.Chat;
using CRM.Medical.Infrastructure.Configuration;
using CRM.Medical.Infrastructure.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Notifications, push messages and chat.</summary>
internal static class MessagingRegistration
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FirebaseOptions>(configuration.GetSection(FirebaseOptions.SectionName));
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDeviceTokenService, DeviceTokenService>();
        services.AddScoped<NotificationAudienceResolver>();
        services.AddScoped<NotificationDispatcher>();
        services.AddSingleton<IFirebasePushSender, FirebasePushSender>();
        services.AddHostedService<SubscriptionReminderHostedService>();

        services.AddScoped<IConversationStore, ConversationStore>();
        services.AddScoped<IMessageStore, MessageStore>();
        services.AddScoped<ChatContactDirectory>();
        services.AddScoped<IChatAuthorizationService, ChatAuthorizationService>();
        services.AddScoped<IChatUserProfileReader, EfChatUserProfileReader>();
        services.AddScoped<IChatUserSummaryLookup, ChatUserSummaryLookup>();

        return services;
    }
}
