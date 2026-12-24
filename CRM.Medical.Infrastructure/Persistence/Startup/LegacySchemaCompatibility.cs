using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Persistence;

/// <summary>
/// Brings databases that were created outside EF migrations up to the shape the migrations expect.
/// Every script in <c>Scripts/</c> is idempotent.
/// </summary>
internal sealed class LegacySchemaCompatibility(
    MedicalDbContext db,
    DatabaseSchemaInspector schema,
    ILogger logger)
{
    private static readonly IReadOnlyList<CompatibilityScript> Scripts =
    [
        new("01_access_policies", RequiredTable: "access_policies"),
        new("02_complaints", RequiredTable: "complaints"),
        new("03_appointments", RequiredTable: "appointments"),
        new("04_ads"),
        new("05_banners", RequiredTable: "banners"),
        new("06_welcome_pages"),
        new("07_pages"),
        new("08_page_translations"),
        new("09_content_blocks"),
        new("10_content_versions"),
        new("11_block_localizations"),
        new("12_category_medical"),
        new("13_medical_tests_category", RequiredTable: "medical_tests")
    ];

    public async Task ApplyAsync()
    {
        foreach (var script in Scripts)
        {
            if (script.RequiredTable is { } table && !await schema.TableExistsAsync(table))
            {
                logger.LogDebug("Skipped compatibility script {Script}: table {Table} does not exist yet.", script.Name, table);
                continue;
            }

            // ExecuteSqlRaw treats braces as format placeholders.
            var sql = ReadScript(script.Name).Replace("{", "{{").Replace("}", "}}");
            await db.Database.ExecuteSqlRawAsync(sql);
            logger.LogInformation("Applied compatibility script {Script}.", script.Name);
        }
    }

    private static string ReadScript(string name)
    {
        var resource = $"CRM.Medical.Infrastructure.Persistence.Startup.Scripts.{name}.sql";
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Embedded script '{resource}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private sealed record CompatibilityScript(string Name, string? RequiredTable = null);
}
