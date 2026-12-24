using System.Text.Json;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Constants;

namespace CRM.Medical.Application.Features.Pages;

internal static class PageFeatureHelpers
{
    public static string NormalizeStatus(string status)
    {
        var trimmed = status.Trim();
        var match = PagePublishStatuses.All
            .FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase));

        return match ?? trimmed;
    }

    public static string NormalizeLanguage(string language) => language.Trim();

    public static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    public static IReadOnlyList<string> NormalizeVisibleToRoles(IReadOnlyList<string>? roles)
    {
        if (roles is null || roles.Count == 0)
            return Array.Empty<string>();

        return roles
            .Select(role => role.Trim())
            .Where(role => !string.IsNullOrEmpty(role))
            .Select(role => UserRoles.All.FirstOrDefault(
                knownRole => string.Equals(knownRole, role, StringComparison.OrdinalIgnoreCase)) ?? role)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool IsVisibleToUser(IEnumerable<string> visibleToRoles, IReadOnlyList<string> userRoles)
    {
        var allowedRoles = visibleToRoles as IReadOnlyList<string> ?? visibleToRoles.ToList();
        if (allowedRoles.Count == 0)
            return true;

        if (userRoles.Count == 0)
            return false;

        return allowedRoles.Any(role =>
            userRoles.Contains(role, StringComparer.OrdinalIgnoreCase));
    }

    public static JsonDocument? ToJsonDocument(JsonElement? value)
    {
        if (value is null)
            return null;

        var element = value.Value;
        if (element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
            return null;

        return JsonDocument.Parse(element.GetRawText());
    }
}
