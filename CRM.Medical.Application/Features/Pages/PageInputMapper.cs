using CRM.Medical.Domain.Constants;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Pages;

/// <summary>Turns the create/update page input into entities.</summary>
internal static class PageInputMapper
{
    public static (DateTime? PublishScheduledAt, DateTime? PublishedAt) ResolvePublishingDates(
        string publishStatus,
        DateTime? publishScheduledAt,
        DateTime? publishedAt,
        DateTime now)
    {
        if (string.Equals(publishStatus, PagePublishStatuses.Published, StringComparison.OrdinalIgnoreCase))
            return (null, publishedAt ?? now);

        if (string.Equals(publishStatus, PagePublishStatuses.Scheduled, StringComparison.OrdinalIgnoreCase))
            return (publishScheduledAt, null);

        return (null, null);
    }

    public static PageTranslation MapTranslation(PageTranslationInput input) =>
        new()
        {
            Language = PageFeatureHelpers.NormalizeLanguage(input.Language),
            Title = input.Title.Trim(),
            Slug = PageFeatureHelpers.NormalizeSlug(input.Slug),
            MetaTitle = NormalizeOptional(input.MetaTitle),
            MetaDescription = NormalizeOptional(input.MetaDescription),
            MetaKeywords = NormalizeOptional(input.MetaKeywords),
            OpenGraphImageUrl = NormalizeOptional(input.OpenGraphImageUrl),
            CanonicalUrl = NormalizeOptional(input.CanonicalUrl),
            BreadcrumbTitle = NormalizeOptional(input.BreadcrumbTitle)
        };

    public static ContentBlock MapContentBlock(ContentBlockInput input, DateTime now) =>
        new()
        {
            BlockType = input.BlockType.Trim(),
            Order = input.Order,
            CustomCssClass = NormalizeOptional(input.CustomCssClass),
            CustomStyles = PageFeatureHelpers.ToJsonDocument(input.CustomStyles),
            Animation = NormalizeOptional(input.Animation),
            VisibilityRules = PageFeatureHelpers.ToJsonDocument(input.VisibilityRules),
            IsActive = input.IsActive,
            CreatedAt = now,
            Localizations = input.Localizations.Select(MapLocalization).ToList()
        };

    private static BlockLocalization MapLocalization(BlockLocalizationInput input) =>
        new()
        {
            Language = PageFeatureHelpers.NormalizeLanguage(input.Language),
            Heading = NormalizeOptional(input.Heading),
            Subheading = NormalizeOptional(input.Subheading),
            Description = NormalizeOptional(input.Description),
            ContentData = PageFeatureHelpers.ToJsonDocument(input.ContentData),
            MediaUrl = NormalizeOptional(input.MediaUrl),
            MediaAltText = NormalizeOptional(input.MediaAltText),
            ButtonText = NormalizeOptional(input.ButtonText),
            ButtonLink = NormalizeOptional(input.ButtonLink),
            ButtonStyle = NormalizeOptional(input.ButtonStyle)
        };

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
