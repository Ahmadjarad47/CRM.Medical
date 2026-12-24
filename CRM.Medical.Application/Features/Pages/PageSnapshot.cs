using System.Text.Json;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Pages;

/// <summary>The full page content saved with every version, so older versions can be shown.</summary>
internal static class PageSnapshot
{
    public static JsonDocument BuildSnapshot(Page page)
    {
        var snapshot = new
        {
            page.TemplateKey,
            page.ParentId,
            page.Order,
            page.PublishStatus,
            page.PublishScheduledAt,
            page.PublishedAt,
            page.IsVisibleInNav,
            page.IsActive,
            VisibleToRoles = page.VisibleToRoles.OrderBy(r => r, StringComparer.OrdinalIgnoreCase).ToList(),
            Translations = page.Translations
                .OrderBy(t => t.Language)
                .Select(t => new
                {
                    t.Language,
                    t.Title,
                    t.Slug,
                    t.MetaTitle,
                    t.MetaDescription,
                    t.MetaKeywords,
                    t.OpenGraphImageUrl,
                    t.CanonicalUrl,
                    t.BreadcrumbTitle
                })
                .ToList(),
            ContentBlocks = page.ContentBlocks
                .OrderBy(b => b.Order)
                .ThenBy(b => b.Id)
                .Select(b => new
                {
                    b.BlockType,
                    b.Order,
                    b.CustomCssClass,
                    CustomStyles = b.CustomStyles?.RootElement.Clone(),
                    b.Animation,
                    VisibilityRules = b.VisibilityRules?.RootElement.Clone(),
                    b.IsActive,
                    Localizations = b.Localizations
                        .OrderBy(l => l.Language)
                        .Select(l => new
                        {
                            l.Language,
                            l.Heading,
                            l.Subheading,
                            l.Description,
                            ContentData = l.ContentData?.RootElement.Clone(),
                            l.MediaUrl,
                            l.MediaAltText,
                            l.ButtonText,
                            l.ButtonLink,
                            l.ButtonStyle
                        })
                        .ToList()
                })
                .ToList()
        };

        return JsonSerializer.SerializeToDocument(snapshot);
    }
}
