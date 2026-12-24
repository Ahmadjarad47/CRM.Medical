using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Pages;

/// <summary>Picks the requested language, then English, then whatever exists.</summary>
internal static class PageLocalizationPicker
{
    public static PageTranslation? PickBestTranslation(IEnumerable<PageTranslation> translations, string language)
    {
        var list = translations.ToList();
        if (list.Count == 0)
            return null;

        return list.FirstOrDefault(t => string.Equals(t.Language, language, StringComparison.OrdinalIgnoreCase))
               ?? list.FirstOrDefault(t => string.Equals(t.Language, "en-US", StringComparison.OrdinalIgnoreCase))
               ?? list[0];
    }

    public static BlockLocalization? PickBestLocalization(IEnumerable<BlockLocalization> localizations, string language)
    {
        var list = localizations.ToList();
        if (list.Count == 0)
            return null;

        return list.FirstOrDefault(t => string.Equals(t.Language, language, StringComparison.OrdinalIgnoreCase))
               ?? list.FirstOrDefault(t => string.Equals(t.Language, "en-US", StringComparison.OrdinalIgnoreCase))
               ?? list[0];
    }
}
