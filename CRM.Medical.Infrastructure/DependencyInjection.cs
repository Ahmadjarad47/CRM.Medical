using CRM.Medical.Infrastructure.Registration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpClient();

        // Hosted services start in registration order: connectivity check first, seeding last.
        return services
            .AddPersistence()
            .AddIdentityAndAuth(configuration)
            .AddAccessPolicies()
            .AddStorage(configuration)
            .AddCaching(configuration)
            .AddContent()
            .AddMedicalWorkflow()
            .AddStore()
            .AddBusinessRequests()
            .AddMessaging(configuration)
            .AddSeeding(configuration);
    }
}
