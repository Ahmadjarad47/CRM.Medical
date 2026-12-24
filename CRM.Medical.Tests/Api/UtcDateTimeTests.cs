using System.Text.Json;
using CRM.Medical.API.Binding;

namespace CRM.Medical.Tests.Api;

public sealed class UtcDateTimeTests
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new UtcDateTimeJsonConverter() } };

    [Theory]
    [InlineData("\"2026-06-01\"")]
    [InlineData("\"2026-06-01T00:00:00Z\"")]
    [InlineData("\"2026-06-01T03:00:00+03:00\"")]
    public void Dates_are_always_read_as_utc(string json)
    {
        var value = JsonSerializer.Deserialize<DateTime>(json, Options);

        Assert.Equal(DateTimeKind.Utc, value.Kind);
        Assert.Equal(new DateTime(2026, 6, 1), value);
    }

    [Fact]
    public void Missing_dates_stay_missing() =>
        Assert.Null(JsonSerializer.Deserialize<DateTime?>("null", Options));
}
