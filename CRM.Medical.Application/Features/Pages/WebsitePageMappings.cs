using CRM.Medical.Application.Features.Pages.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Pages;

/// <summary>Maps pages for the public website, in one language.</summary>
internal static class WebsitePageMappings
{
    public static WebsitePageDto ToWebsiteDto(this Page page, string language)
    {
        var translation = PageLocalizationPicker.PickBestTranslation(page.Translations, language)
            ?? throw new InvalidOperationException("Page must contain at least one translation.");

        var blocks = page.ContentBlocks
            .Where(b => b.IsActive)
            .OrderBy(b => b.Order)
            .ThenBy(b => b.Id)
            .Select(b =>
            {
                var localization = PageLocalizationPicker.PickBestLocalization(b.Localizations, language);
                return new WebsiteContentBlockDto(
                    b.Id,
                    b.BlockType,
                    b.Order,
                    b.CustomCssClass,
                    b.CustomStyles?.RootElement.Clone(),
                    b.Animation,
                    localization?.Heading,
                    localization?.Subheading,
                    localization?.Description,
                    localization?.ContentData?.RootElement.Clone(),
                    localization?.MediaUrl,
                    localization?.MediaAltText,
                    localization?.ButtonText,
                    localization?.ButtonLink,
                    localization?.ButtonStyle);
            })
            .ToList();

        return new WebsitePageDto(
            page.Id,
            page.TemplateKey,
            page.ParentId,
            page.Order,
            translation.Language,
            translation.Title,
            translation.Slug,
            translation.MetaTitle,
            translation.MetaDescription,
            translation.MetaKeywords,
            translation.OpenGraphImageUrl,
            translation.CanonicalUrl,
            translation.BreadcrumbTitle,
            blocks);
    }

    public static WebsiteNavigationPageDto ToWebsiteNavigationDto(this Page page, string language)
    {
        var translation = PageLocalizationPicker.PickBestTranslation(page.Translations, language)
            ?? throw new InvalidOperationException("Page must contain at least one translation.");

        return new WebsiteNavigationPageDto(
            page.Id,
            page.TemplateKey,
            page.ParentId,
            page.Order,
            translation.Language,
            translation.Title,
            translation.Slug,
            translation.BreadcrumbTitle);
    }
}
