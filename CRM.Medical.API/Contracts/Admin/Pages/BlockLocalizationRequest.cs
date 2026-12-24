using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CRM.Medical.API.Contracts.Admin.Pages;

public sealed class BlockLocalizationRequest
{
    [Required(ErrorMessage = "Language is required.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Language is required.")]
    public string Language { get; set; } = default!;

    [StringLength(300)]
    public string? Heading { get; set; }

    [StringLength(600)]
    public string? Subheading { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }

    public JsonElement? ContentData { get; set; }

    [StringLength(2048)]
    public string? MediaUrl { get; set; }

    [StringLength(500)]
    public string? MediaAltText { get; set; }

    [StringLength(300)]
    public string? ButtonText { get; set; }

    [StringLength(2048)]
    public string? ButtonLink { get; set; }

    [StringLength(100)]
    public string? ButtonStyle { get; set; }
}
