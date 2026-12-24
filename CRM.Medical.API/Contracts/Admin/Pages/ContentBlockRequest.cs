using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CRM.Medical.API.Contracts.Admin.Pages;

public sealed class ContentBlockRequest
{
    [Required(ErrorMessage = "BlockType is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "BlockType is required.")]
    public string BlockType { get; set; } = default!;

    public int Order { get; set; }

    [StringLength(200)]
    public string? CustomCssClass { get; set; }

    public JsonElement? CustomStyles { get; set; }

    [StringLength(100)]
    public string? Animation { get; set; }

    public JsonElement? VisibilityRules { get; set; }

    public bool IsActive { get; set; } = true;

    public List<BlockLocalizationRequest> Localizations { get; set; } = [];
}
