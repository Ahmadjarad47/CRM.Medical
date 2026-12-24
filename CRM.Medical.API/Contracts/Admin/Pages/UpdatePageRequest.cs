using System.ComponentModel.DataAnnotations;

namespace CRM.Medical.API.Contracts.Admin.Pages;

public sealed class UpdatePageRequest
{
    [Required(ErrorMessage = "TemplateKey is required.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "TemplateKey is required.")]
    public string TemplateKey { get; set; } = default!;

    public int? ParentId { get; set; }

    public int Order { get; set; }

    [Required(ErrorMessage = "PublishStatus is required.")]
    [StringLength(32, MinimumLength = 1, ErrorMessage = "PublishStatus is required.")]
    public string PublishStatus { get; set; } = "Draft";

    public DateTime? PublishScheduledAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public bool IsVisibleInNav { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public List<string> VisibleToRoles { get; set; } = [];

    [Required(ErrorMessage = "At least one translation is required.")]
    [MinLength(1, ErrorMessage = "At least one translation is required.")]
    public List<PageTranslationRequest> Translations { get; set; } = [];

    public List<ContentBlockRequest> ContentBlocks { get; set; } = [];

    [StringLength(2000)]
    public string? ChangeNotes { get; set; }
}
