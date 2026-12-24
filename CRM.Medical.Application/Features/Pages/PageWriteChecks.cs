using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Application.Features.Pages;

/// <summary>Rules shared by creating and updating a page: unique key, existing parent, unique slugs.</summary>
internal static class PageWriteChecks
{
    public static async Task EnsureValidAsync(
        IPageRepository pages,
        string templateKey,
        int? parentId,
        IEnumerable<PageTranslationInput> translations,
        int? excludePageId,
        CancellationToken cancellationToken)
    {
        if (await pages.TemplateKeyExistsAsync(templateKey, excludePageId, cancellationToken))
            throw new BusinessRuleException("Invalid page data", $"Template key '{templateKey}' already exists.");

        if (parentId is { } id && await pages.GetByIdWithDetailsAsync(id, cancellationToken) is null)
            throw new ApplicationNotFoundException($"Parent page '{id}' was not found.");

        foreach (var translation in translations)
        {
            var language = PageFeatureHelpers.NormalizeLanguage(translation.Language);
            var slug = PageFeatureHelpers.NormalizeSlug(translation.Slug);
            if (await pages.SlugExistsAsync(language, slug, excludePageId, cancellationToken))
                throw new BusinessRuleException("Invalid page data", $"Slug '{slug}' already exists for language '{language}'.");
        }
    }
}
