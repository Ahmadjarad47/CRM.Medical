using System.Text.Json;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Reads parameter names and values from the free-form schema and metadata JSON.</summary>
internal static class TestRequestParameterReader
{
    public static JsonElement UnwrapParameterSchema(JsonElement schema)
    {
        if (schema.ValueKind == JsonValueKind.Object)
        {
            foreach (var propertyName in new[] { "parameters", "fields", "items", "schema" })
            {
                if (schema.TryGetProperty(propertyName, out var nested) &&
                    nested.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                    return nested;
            }
        }

        return schema;
    }

    public static JsonElement? UnwrapMetadataValues(JsonElement? values)
    {
        if (values is null)
            return null;

        if (values.Value.ValueKind == JsonValueKind.Object)
        {
            foreach (var propertyName in new[] { "values", "parameters", "data", "results", "metadata" })
            {
                if (values.Value.TryGetProperty(propertyName, out var nested) &&
                    nested.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                    return nested;
            }
        }

        return values;
    }

    public static JsonElement? ResolveParameterValue(JsonElement schemaItem, JsonElement? values, int index)
    {
        if (values is null)
            return null;

        if (values.Value.ValueKind == JsonValueKind.Array)
        {
            var valuesArray = values.Value;
            return index < valuesArray.GetArrayLength() ? valuesArray[index] : null;
        }

        if (values.Value.ValueKind != JsonValueKind.Object)
            return index == 0 ? values : null;

        if (schemaItem.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var candidate in GetCandidateKeys(schemaItem))
        {
            if (values.Value.TryGetProperty(candidate, out var objectValue))
                return objectValue;
        }

        return null;
    }

    public static JsonElement? ResolvePropertyValue(JsonElement? values, string propertyName, int index)
    {
        if (values is null)
            return null;

        if (values.Value.ValueKind == JsonValueKind.Object &&
            values.Value.TryGetProperty(propertyName, out var objectValue))
            return objectValue;

        if (values.Value.ValueKind == JsonValueKind.Array)
        {
            var valuesArray = values.Value;
            return index < valuesArray.GetArrayLength() ? valuesArray[index] : null;
        }

        return null;
    }

    private static IEnumerable<string> GetCandidateKeys(JsonElement schemaItem)
    {
        foreach (var key in new[]
                 {
                     GetStringProperty(schemaItem, "key"),
                     GetStringProperty(schemaItem, "code"),
                     GetStringProperty(schemaItem, "id"),
                     GetStringProperty(schemaItem, "name"),
                     GetStringProperty(schemaItem, "parameterName"),
                     GetStringProperty(schemaItem, "nameEn"),
                     GetStringProperty(schemaItem, "nameAr")
                 })
        {
            if (!string.IsNullOrWhiteSpace(key))
                yield return key!;
        }
    }

    public static string? GetStringProperty(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    public static JsonElement? CloneJsonElement(JsonElement? element) =>
        element is null
            ? null
            : JsonSerializer.Deserialize<JsonElement>(element.Value.GetRawText());
}
