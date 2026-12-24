using CRM.Medical.Infrastructure.Seeding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Roles and optional demo accounts.</summary>
internal static class SeedingRegistration
{
    public static IServiceCollection AddSeeding(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DevelopmentSeedOptions>(
            configuration.GetSection(DevelopmentSeedOptions.SectionName));
        services.AddHostedService<IdentityRoleSeedHostedService>();
        services.AddHostedService<DevelopmentUserSeedHostedService>();

        return services;
    }
}
