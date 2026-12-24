namespace CRM.Medical.Application.Common.Queries;

/// <summary>One part of a search text: an optional field, a value, and whether it excludes matches.</summary>
internal sealed record SearchToken(string? Field, string Value, bool IsNegative);
