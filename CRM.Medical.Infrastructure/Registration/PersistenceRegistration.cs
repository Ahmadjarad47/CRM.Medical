using CRM.Medical.Application.Configuration.Database;
using CRM.Medical.Application.Health;
using CRM.Medical.Infrastructure.Configuration;
using CRM.Medical.Infrastructure.Diagnostics;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Database context, connection settings and health diagnostics.</summary>
internal static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddOptions<DatabaseSettings>();
        services.ConfigureOptions<DatabaseSettingsFromEnvironmentConfigurer>();
        services.AddSingleton<IDatabaseConnectionStringBuilder, NpgsqlDatabaseConnectionStringBuilder>();

        services.AddDbContext<MedicalDbContext>((sp, options) =>
        {
            var settings = sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
            var csBuilder = sp.GetRequiredService<IDatabaseConnectionStringBuilder>();
            options.UseNpgsql(csBuilder.Build(settings));
        });

        services.AddSingleton<DatabaseConnectionReport>();
        services.AddSingleton<IDatabaseHealthSnapshotProvider, DatabaseHealthSnapshotProvider>();
        services.AddHostedService<DatabaseConnectivityHostedService>();

        return services;
    }
}
