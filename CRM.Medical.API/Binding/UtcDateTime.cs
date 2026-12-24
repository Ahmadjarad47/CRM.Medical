namespace CRM.Medical.API.Binding;

/// <summary>
/// The database stores UTC and rejects any other kind, so a date sent without an offset
/// ("2026-06-01") is read as UTC, and one with an offset is converted.
/// </summary>
internal static class UtcDateTime
{
    public static DateTime Normalize(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
