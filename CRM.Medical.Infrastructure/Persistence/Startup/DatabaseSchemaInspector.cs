using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Persistence;

/// <summary>Reads the live PostgreSQL schema through the context's own connection (never disposes it).</summary>
internal sealed class DatabaseSchemaInspector(MedicalDbContext db)
{
    private const string DefaultSchema = "public";

    public async Task<bool> HasApplicationTablesAsync() =>
        await CountAsync(
            $"""
            SELECT count(*)::int AS "Value"
            FROM information_schema.tables
            WHERE table_schema = {DefaultSchema}
              AND table_type = 'BASE TABLE'
              AND table_name <> '__EFMigrationsHistory'
            """) > 0;

    public async Task<bool> TableExistsAsync(string table, string? schema = null) =>
        await CountAsync(
            $"""
            SELECT count(*)::int AS "Value"
            FROM information_schema.tables
            WHERE table_schema = {schema ?? DefaultSchema}
              AND table_name = {table}
            """) > 0;

    public async Task<bool> ColumnExistsAsync(string table, string column, string? schema = null) =>
        await IsColumnNullableAsync(table, column, schema) is not null;

    /// <summary>Returns <c>null</c> when the column does not exist.</summary>
    public async Task<bool?> IsColumnNullableAsync(string table, string column, string? schema = null)
    {
        var rows = await db.Database.SqlQuery<string>(
            $"""
            SELECT is_nullable::text AS "Value"
            FROM information_schema.columns
            WHERE table_schema = {schema ?? DefaultSchema}
              AND table_name = {table}
              AND column_name = {column}
            """).ToListAsync();

        return rows.Count == 0
            ? null
            : string.Equals(rows[0], "YES", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<int> CountAsync(FormattableString sql) =>
        (await db.Database.SqlQuery<int>(sql).ToListAsync()).Single();
}
