using CRM.Medical.Application.Configuration.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace CRM.Medical.Infrastructure.Persistence;

public static class DatabaseMigrationStartupExtensions
{
    private const int MaxMigrationAttempts = 10;

    public static async Task ApplyDatabaseMigrationsWithBaselineAsync(this IServiceProvider services, ILogger logger)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();
        var settings = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value;

        if (!settings.AutoMigrate)
        {
            logger.LogInformation("Database auto migration is disabled by configuration.");
            return;
        }

        try
        {
            await db.Database.OpenConnectionAsync();
            var schema = new DatabaseSchemaInspector(db);

            // Compatibility scripts repair databases created before migrations were tracked.
            // An empty database must be built by the migrations alone.
            if (await schema.HasApplicationTablesAsync())
                await new LegacySchemaCompatibility(db, schema, logger).ApplyAsync();

            await MigrateWithBaselineRetryAsync(db, schema, settings, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database migration failed. Application startup will continue without crashing.");
        }
    }

    private static async Task MigrateWithBaselineRetryAsync(
        MedicalDbContext db,
        DatabaseSchemaInspector schema,
        DatabaseSettings settings,
        ILogger logger)
    {
        var baseliner = new MigrationBaseliner(db, schema, logger);

        for (var attempt = 1; attempt <= MaxMigrationAttempts; attempt++)
        {
            try
            {
                if (settings.BaselineExistingDatabase)
                    await baseliner.BaselineExistingSchemaAsync();

                await db.Database.MigrateAsync();
                logger.LogInformation("Database migration completed successfully.");
                return;
            }
            catch (Exception ex) when (attempt < MaxMigrationAttempts
                                       && settings.BaselineExistingDatabase
                                       && IsMigrationConflict(ex))
            {
                logger.LogWarning(
                    ex,
                    "Migration conflict on attempt {Attempt}, re-baselining pending migrations and retrying.",
                    attempt);
            }
        }
    }

    private static bool IsMigrationConflict(Exception ex)
    {
        var postgres = ex as PostgresException ?? ex.InnerException as PostgresException;
        return postgres?.SqlState is PostgresErrorCodes.DuplicateColumn
            or PostgresErrorCodes.DuplicateTable
            or PostgresErrorCodes.DuplicateObject;
    }
}
