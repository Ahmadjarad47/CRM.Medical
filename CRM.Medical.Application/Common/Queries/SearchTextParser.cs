using System.Text.RegularExpressions;

namespace CRM.Medical.Application.Common.Queries;

/// <summary>Splits a search text into tokens; supports "quoted text", field:value and -excluded.</summary>
internal static partial class SearchTextParser
{
    public static List<SearchToken> ParseSearch(string input)
    {
        var tokens = new List<SearchToken>();
        foreach (Match match in SearchRegex().Matches(input))
        {
            var raw = match.Groups[1].Success ? match.Groups[1].Value : match.Value;
            raw = raw.Trim();
            if (raw.Length == 0)
                continue;

            var isNegative = raw.StartsWith("-", StringComparison.Ordinal);
            if (isNegative)
                raw = raw[1..].Trim();

            if (raw.Length == 0)
                continue;

            var separator = raw.IndexOf(':');
            if (separator > 0 && separator < raw.Length - 1)
            {
                var field = raw[..separator].Trim();
                var value = raw[(separator + 1)..].Trim().Trim('"');
                if (field.Length > 0 && value.Length > 0)
                    tokens.Add(new SearchToken(field, value, isNegative));
                continue;
            }

            tokens.Add(new SearchToken(null, raw.Trim('"'), isNegative));
        }

        return tokens;
    }

    [GeneratedRegex("\"([^\"]+)\"|\\S+")]
    private static partial Regex SearchRegex();
}
