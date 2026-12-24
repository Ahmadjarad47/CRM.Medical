using System.Text.Json;
using CRM.Medical.Application.Features.TestRequests.DTOs;
using static CRM.Medical.Infrastructure.MedicalWorkflow.TestRequestParameterReader;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Combines a test's parameter schema with the values stored on the request.</summary>
internal static class TestRequestParameterBuilder
{
    public static IReadOnlyList<TestRequestParameterItemDto> BuildParameterItems(
        JsonDocument? parameterSchema,
        JsonDocument? metadata)
    {
        if (parameterSchema is null)
            return [];

        var schema = UnwrapParameterSchema(parameterSchema.RootElement);
        var values = UnwrapMetadataValues(metadata?.RootElement);
        var items = new List<TestRequestParameterItemDto>();

        if (schema.ValueKind == JsonValueKind.Array)
        {
            var index = 0;
            foreach (var schemaItem in schema.EnumerateArray())
            {
                var value = ResolveParameterValue(schemaItem, values, index);
                var mapped = MapSchemaItem(schemaItem, value, index);
                if (mapped is not null)
                    items.Add(mapped);

                index++;
            }

            return items;
        }

        if (schema.ValueKind == JsonValueKind.Object)
        {
            var index = 0;
            foreach (var property in schema.EnumerateObject())
            {
                var value = ResolvePropertyValue(values, property.Name, index);
                items.Add(new TestRequestParameterItemDto(
                    property.Name,
                    null,
                    property.Name,
                    CloneJsonElement(value)));
                index++;
            }
        }

        return items;
    }

    private static TestRequestParameterItemDto? MapSchemaItem(
        JsonElement schemaItem,
        JsonElement? value,
        int index)
    {
        if (schemaItem.ValueKind != JsonValueKind.Object)
        {
            var fallbackName = schemaItem.ToString();
            return string.IsNullOrWhiteSpace(fallbackName)
                ? null
                : new TestRequestParameterItemDto(fallbackName, null, null, CloneJsonElement(value));
        }

        var parameterName =
            GetStringProperty(schemaItem, "parameterName") ??
            GetStringProperty(schemaItem, "name") ??
            GetStringProperty(schemaItem, "nameEn") ??
            GetStringProperty(schemaItem, "label") ??
            GetStringProperty(schemaItem, "title") ??
            GetStringProperty(schemaItem, "key") ??
            GetStringProperty(schemaItem, "code") ??
            $"Parameter {index + 1}";

        var parameterNameAr =
            GetStringProperty(schemaItem, "parameterNameAr") ??
            GetStringProperty(schemaItem, "nameAr") ??
            GetStringProperty(schemaItem, "labelAr") ??
            GetStringProperty(schemaItem, "titleAr");

        var parameterKey =
            GetStringProperty(schemaItem, "key") ??
            GetStringProperty(schemaItem, "code") ??
            GetStringProperty(schemaItem, "id") ??
            GetStringProperty(schemaItem, "name") ??
            GetStringProperty(schemaItem, "parameterName");

        return new TestRequestParameterItemDto(
            parameterName,
            parameterNameAr,
            parameterKey,
            CloneJsonElement(value));
    }
}
