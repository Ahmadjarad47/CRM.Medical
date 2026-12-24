using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Persistence;

/// <summary>Marks migrations as applied when the live schema already contains everything they create.</summary>
internal sealed class MigrationBaseliner(
    MedicalDbContext db,
    DatabaseSchemaInspector schema,
    ILogger logger)
{
    public async Task BaselineExistingSchemaAsync()
    {
        var pendingMigrations = (await db.Database.GetPendingMigrationsAsync()).ToList();
        if (pendingMigrations.Count == 0)
            return;

        await EnsureHistoryTableExistsAsync();

        var migrationsAssembly = db.GetService<IMigrationsAssembly>();
        var baselineCount = 0;

        foreach (var migrationId in pendingMigrations)
        {
            if (!migrationsAssembly.Migrations.TryGetValue(migrationId, out var migrationType))
                continue;

            var migration = migrationsAssembly.CreateMigration(migrationType, db.Database.ProviderName!);
            if (!await IsAlreadyInSchemaAsync(migration))
                continue;

            await InsertHistoryRowAsync(migrationId);
            baselineCount++;
        }

        if (baselineCount > 0)
        {
            logger.LogWarning(
                "Baselined {BaselineCount} migration(s) into __EFMigrationsHistory for existing schema.",
                baselineCount);
        }
    }

    private async Task<bool> IsAlreadyInSchemaAsync(Migration migration)
    {
        var createTables = migration.UpOperations.OfType<CreateTableOperation>().ToList();
        var addColumns = migration.UpOperations.OfType<AddColumnOperation>().ToList();
        var alterColumns = migration.UpOperations.OfType<AlterColumnOperation>().ToList();

        if (createTables.Count + addColumns.Count + alterColumns.Count == 0)
            return false;

        foreach (var operation in createTables)
        {
            if (!await schema.TableExistsAsync(operation.Name, operation.Schema))
                return false;
        }

        foreach (var operation in addColumns)
        {
            if (!await schema.ColumnExistsAsync(operation.Table, operation.Name, operation.Schema))
                return false;
        }

        foreach (var operation in alterColumns)
        {
            var isNullable = await schema.IsColumnNullableAsync(operation.Table, operation.Name, operation.Schema);
            if (isNullable != operation.IsNullable)
                return false;
        }

        return true;
    }

    private Task EnsureHistoryTableExistsAsync() =>
        db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                "MigrationId" character varying(150) NOT NULL,
                "ProductVersion" character varying(32) NOT NULL,
                CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
            );
            """);

    private Task InsertHistoryRowAsync(string migrationId) =>
        db.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
            VALUES ({migrationId}, {ProductInfo.GetVersion()})
            ON CONFLICT ("MigrationId") DO NOTHING;
            """);
}
