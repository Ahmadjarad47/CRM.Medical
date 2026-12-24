using System.ComponentModel.DataAnnotations;

namespace CRM.Medical.API.Contracts.Admin.Pages;

public sealed class PageTranslationRequest
{
    [Required(ErrorMessage = "Language is required.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Language is required.")]
    public string Language { get; set; } = default!;

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(300, MinimumLength = 1, ErrorMessage = "Title is required.")]
    public string Title { get; set; } = default!;

    [Required(ErrorMessage = "Slug is required.")]
    [StringLength(300, MinimumLength = 1, ErrorMessage = "Slug is required.")]
    public string Slug { get; set; } = default!;

    [StringLength(300)]
    public string? MetaTitle { get; set; }

    [StringLength(1000)]
    public string? MetaDescription { get; set; }

    [StringLength(1000)]
    public string? MetaKeywords { get; set; }

    [StringLength(2048)]
    public string? OpenGraphImageUrl { get; set; }

    [StringLength(2048)]
    public string? CanonicalUrl { get; set; }

    [StringLength(300)]
    public string? BreadcrumbTitle { get; set; }
}
