using System.Text.Json;
using System.Text.Json.Serialization;

namespace CRM.Medical.API.Binding;

/// <summary>Reads dates in JSON bodies as UTC; writing is unchanged.</summary>
internal sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        UtcDateTime.Normalize(reader.GetDateTime());

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
